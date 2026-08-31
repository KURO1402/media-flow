using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MediaFlow.WINDOWS.Models;

namespace MediaFlow.WINDOWS.Services
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public ApiException(string mensaje, int statusCode) : base(mensaje)
        {
            StatusCode = statusCode;
        }
    }

    public static class ApiClient
    {
        private static readonly HttpClient _http = new();
        private static bool _inicializado;

        // Lee appsettings.json (junto al .exe) y configura la BaseAddress del HttpClient.
        // Se llama una sola vez, al arrancar la app (ver App.xaml.cs).
        public static void Inicializar()
        {
            if (_inicializado) return;

            var rutaConfig = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var json = File.ReadAllText(rutaConfig);
            using var documento = JsonDocument.Parse(json);
            var apiBaseUrl = documento.RootElement.GetProperty("ApiBaseUrl").GetString()
                ?? throw new InvalidOperationException("Falta 'ApiBaseUrl' en appsettings.json");

            _http.BaseAddress = new Uri(apiBaseUrl);
            _inicializado = true;
        }

        private static void AdjuntarToken()
        {
            _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(SesionActual.Token)
                ? null
                : new AuthenticationHeaderValue("Bearer", SesionActual.Token);
        }

        private static async Task<T> LeerRespuestaAsync<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return (await response.Content.ReadFromJsonAsync<T>())!;

            await LanzarErrorAsync(response);
            throw new InvalidOperationException();
        }

        private static async Task LanzarErrorAsync(HttpResponseMessage response)
        {
            string mensaje = response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "Sesión expirada o credenciales inválidas.",
                System.Net.HttpStatusCode.Forbidden => "No tienes permisos para realizar esta acción.",
                System.Net.HttpStatusCode.NotFound => "El recurso solicitado no existe.",
                _ => $"Ocurrió un error al comunicarse con la API (Código: {(int)response.StatusCode})."
            };

            try
            {
                var rawContent = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrWhiteSpace(rawContent))
                {
                    using var doc = JsonDocument.Parse(rawContent);
                    var root = doc.RootElement;

                    // 1. Intenta leer propiedad "mensaje" (ApiErrorDto personalizado)
                    if (root.TryGetProperty("mensaje", out var mensajeProp) && !string.IsNullOrWhiteSpace(mensajeProp.GetString()))
                    {
                        mensaje = mensajeProp.GetString()!;
                    }
                    // 2. Intenta leer estructuración de validación predeterminada de ASP.NET Core ("errors")
                    else if (root.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                    {
                        var primerosErrores = errorsProp.EnumerateObject()
                            .Select(p => $"{p.Name}: {string.Join(", ", p.Value.EnumerateArray().Select(e => e.GetString()))}");
                        mensaje = string.Join("\n", primerosErrores);
                    }
                }
            }
            catch { /* Si falla la lectura del JSON se preserva el mensaje por defecto */ }

            throw new ApiException(mensaje, (int)response.StatusCode);
        }

        // ---------------------------------------------------
        // AUTH
        // ---------------------------------------------------
        public static async Task<TokenResponseDto> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new { email, password });
            return await LeerRespuestaAsync<TokenResponseDto>(response);
        }

        // ---------------------------------------------------
        // EQUIPOS
        // ---------------------------------------------------
        public static async Task<List<EquipoResponseDto>> GetEquiposAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/equipos");
            return await LeerRespuestaAsync<List<EquipoResponseDto>>(response);
        }

        public static async Task CreateEquipoAsync(EquipoCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/equipos", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public static async Task UpdateEquipoAsync(int id, EquipoUpdateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PutAsJsonAsync($"api/equipos/{id}", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public static async Task DeleteEquipoAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.DeleteAsync($"api/equipos/{id}");
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // MANTENIMIENTOS
        // ---------------------------------------------------
        public static async Task<List<MantenimientoResponseDto>> GetMantenimientosAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/mantenimientos");
            return await LeerRespuestaAsync<List<MantenimientoResponseDto>>(response);
        }

        public static async Task CreateMantenimientoAsync(MantenimientoCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/mantenimientos", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public static async Task FinalizarMantenimientoAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.PatchAsync($"api/mantenimientos/{id}/finalizar", null);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // ASIGNACION_EQUIPOS
        // ---------------------------------------------------
        public static async Task<List<AsignacionEquipoResponseDto>> GetAsignacionesAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/asignacionequipos");
            return await LeerRespuestaAsync<List<AsignacionEquipoResponseDto>>(response);
        }

        public static async Task DevolverAsignacionAsync(int id, AsignacionEquipoDevolucionDto dto)
        {
            AdjuntarToken();
            var response = await _http.PatchAsJsonAsync($"api/asignacionequipos/{id}/devolver", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // INCIDENCIAS PENDIENTES (reportadas desde el Móvil)
        // ---------------------------------------------------
        public static async Task<List<IncidenciaResponseDto>> GetIncidenciasPendientesAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/incidencias/pendientes");
            return await LeerRespuestaAsync<List<IncidenciaResponseDto>>(response);
        }

        public static async Task ResolverIncidenciaAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.PatchAsJsonAsync($"api/incidencias/{id}/resolver", new IncidenciaResolverDto { Resuelta = true });
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }
    }
}
