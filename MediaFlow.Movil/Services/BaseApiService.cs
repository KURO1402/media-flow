using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MediaFlow.Movil.Services
{
    // BUG corregido: antes cada servicio (Escena, Grabacion, Incidencia, Material, Auth)
    // creaba su propio "new HttpClient()". Crear un HttpClient por instancia y no
    // desecharlo agota los sockets del sistema con el uso (el problema clásico de
    // "socket exhaustion" en .NET). Ahora se inyecta un único HttpClient compartido
    // (registrado como singleton en MauiProgram) con la BaseAddress y el timeout
    // configurados una sola vez.
    //
    // También se corrige que el token se ponía en HttpClient.DefaultRequestHeaders,
    // lo cual, al compartir el HttpClient entre servicios y llamadas concurrentes,
    // puede pisar/leer el header incorrecto. Aquí el token se agrega por-request
    // usando HttpRequestMessage, que es seguro entre llamadas simultáneas.
    public abstract class BaseApiService
    {
        protected readonly HttpClient HttpClient;
        private readonly AuthService _authService;

        protected BaseApiService(HttpClient httpClient, AuthService authService)
        {
            HttpClient = httpClient;
            _authService = authService;
        }

        private async Task<HttpRequestMessage> CrearRequestAsync(HttpMethod metodo, string ruta, HttpContent? contenido = null)
        {
            var request = new HttpRequestMessage(metodo, ruta) { Content = contenido };
            var token = await _authService.GetTokenAsync();

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return request;
        }

        protected Task<ApiResponse<T>> GetAsync<T>(string ruta) =>
            EnviarAsync<T>(HttpMethod.Get, ruta);

        protected Task<ApiResponse<T>> PostAsync<T>(string ruta, object body) =>
            EnviarAsync<T>(HttpMethod.Post, ruta, JsonContent.Create(body));

        protected Task<ApiResponse<bool>> PatchAsync(string ruta, object? body = null) =>
            EnviarSinContenidoAsync(HttpMethod.Patch, ruta, body == null ? null : JsonContent.Create(body));

        private async Task<ApiResponse<T>> EnviarAsync<T>(HttpMethod metodo, string ruta, HttpContent? contenido = null)
        {
            try
            {
                using var request = await CrearRequestAsync(metodo, ruta, contenido);
                using var response = await HttpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                    return ApiResponse<T>.Fallido(await FormatearErrorAsync(response));

                // 204 No Content: no hay cuerpo que deserializar.
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    return ApiResponse<T>.Exitoso(default!);

                var data = await response.Content.ReadFromJsonAsync<T>();
                return ApiResponse<T>.Exitoso(data!);
            }
            catch (Exception ex) when (EsErrorDeConexion(ex))
            {
                return ApiResponse<T>.Fallido(MensajeDeConexion(ex));
            }
            catch (JsonException)
            {
                return ApiResponse<T>.Fallido("La respuesta del servidor no tiene el formato esperado.");
            }
        }

        private async Task<ApiResponse<bool>> EnviarSinContenidoAsync(HttpMethod metodo, string ruta, HttpContent? contenido)
        {
            try
            {
                using var request = await CrearRequestAsync(metodo, ruta, contenido);
                using var response = await HttpClient.SendAsync(request);

                return response.IsSuccessStatusCode
                    ? ApiResponse<bool>.Exitoso(true)
                    : ApiResponse<bool>.Fallido(await FormatearErrorAsync(response));
            }
            catch (Exception ex) when (EsErrorDeConexion(ex))
            {
                return ApiResponse<bool>.Fallido(MensajeDeConexion(ex));
            }
        }

        private async Task<string> FormatearErrorAsync(HttpResponseMessage response)
        {
            // 401: el token expiró o es inválido — mensaje claro en vez del cuerpo crudo.
            // Además se limpia la sesión guardada: si no se hace esto, la app se queda
            // con un token muerto y vuelve a fallar con 401 en cada pantalla hasta que
            // el usuario cierre sesión manualmente.
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _authService.Logout();
                return "Tu sesión expiró. Vuelve a iniciar sesión.";
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return "No tienes permiso para realizar esta acción.";

            var cuerpo = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(cuerpo)
                ? $"Error {(int)response.StatusCode}"
                : cuerpo;
        }

        private static bool EsErrorDeConexion(Exception ex) =>
            ex is HttpRequestException or TaskCanceledException or TimeoutException;

        private static string MensajeDeConexion(Exception ex) =>
            ex is TaskCanceledException or TimeoutException
                ? "La solicitud tardó demasiado. Revisa tu conexión e intenta de nuevo."
                : "No se pudo conectar con el servidor. Verifica tu conexión.";
    }
}
