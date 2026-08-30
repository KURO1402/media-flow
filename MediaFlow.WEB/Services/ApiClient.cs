using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaFlow.WEB.Models;

namespace MediaFlow.WEB.Services
{
    // =========================================================
    // Excepción propia para poder mostrar el mensaje de la API
    // directamente en la vista (ModelState) sin exponer detalles internos.
    // =========================================================
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public ApiException(string mensaje, int statusCode) : base(mensaje)
        {
            StatusCode = statusCode;
        }
    }

    public interface IApiClient
    {
        // Auth
        Task<TokenResponseDto> LoginAsync(string email, string password);

        // Producciones
        Task<List<ProduccionResponseDto>> GetProduccionesAsync();
        Task<ProduccionResponseDto?> GetProduccionAsync(int id);
        Task CreateProduccionAsync(ProduccionCreateDto dto);
        Task UpdateProduccionAsync(int id, ProduccionCreateDto dto);
        Task DeleteProduccionAsync(int id);

        // Proyectos
        Task<List<ProyectoResponseDto>> GetProyectosAsync();
        Task<List<ProyectoResponseDto>> GetProyectosPorProduccionAsync(int produccionId);
        Task<ProyectoResponseDto?> GetProyectoAsync(int id);
        Task CreateProyectoAsync(ProyectoCreateDto dto);
        Task UpdateProyectoAsync(int id, ProyectoUpdateDto dto);
        Task DeleteProyectoAsync(int id);

        // Locaciones
        Task<List<LocacionResponseDto>> GetLocacionesAsync();
        Task<LocacionResponseDto?> GetLocacionAsync(int id);
        Task CreateLocacionAsync(LocacionCreateDto dto);
        Task UpdateLocacionAsync(int id, LocacionCreateDto dto);
        Task DeleteLocacionAsync(int id);

        // Escenas
        Task<List<EscenaResponseDto>> GetEscenasAsync();
        Task<List<EscenaResponseDto>> GetEscenasPorProyectoAsync(int proyectoId);
        Task<EscenaResponseDto?> GetEscenaAsync(int id);
        Task CreateEscenaAsync(EscenaCreateDto dto);
        Task UpdateEscenaAsync(int id, EscenaUpdateDto dto);
        Task DeleteEscenaAsync(int id);

        // Recursos (Equipos + Asignación)
        Task<List<EquipoResponseDto>> GetEquiposDisponiblesAsync();
        Task<List<AsignacionEquipoResponseDto>> GetAsignacionesPorEscenaAsync(int escenaId);
        Task AsignarEquipoAsync(AsignacionEquipoCreateDto dto);
        Task<List<UsuarioResponseDto>> GetUsuariosAsync();
        Task RegistrarUsuarioAsync(RegistroUsuarioDto dto);
    }

    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
        }

        // Adjunta el JWT guardado en sesión a cada request antes de enviarla.
        private void AdjuntarToken()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
            _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
        }

        // Centraliza el manejo de errores: si la API responde 400/401/403/404/409,
        // se lanza ApiException con el mensaje que mandó la API para mostrarlo en la vista.
        private async Task<T> LeerRespuestaAsync<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                var resultado = await response.Content.ReadFromJsonAsync<T>();
                return resultado!;
            }

            await LanzarErrorAsync(response);
            throw new InvalidOperationException("No debería llegar aquí.");
        }

        private async Task LanzarErrorAsync(HttpResponseMessage response)
        {
            string mensaje = response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "Sesión expirada o credenciales inválidas. Vuelve a iniciar sesión.",
                System.Net.HttpStatusCode.Forbidden => "No tienes permisos para realizar esta acción.",
                System.Net.HttpStatusCode.NotFound => "El recurso solicitado no existe.",
                _ => "Ocurrió un error al comunicarse con la API."
            };

            try
            {
                var error = await response.Content.ReadFromJsonAsync<ApiErrorDto>();
                if (!string.IsNullOrWhiteSpace(error?.Mensaje))
                    mensaje = error.Mensaje;
            }
            catch { /* la respuesta no traía JSON con mensaje, se usa el mensaje por defecto */ }

            throw new ApiException(mensaje, (int)response.StatusCode);
        }

        // ---------------------------------------------------
        // AUTH
        // ---------------------------------------------------
        public async Task<TokenResponseDto> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new { email, password });
            return await LeerRespuestaAsync<TokenResponseDto>(response);
        }

        // ---------------------------------------------------
        // PRODUCCIONES
        // ---------------------------------------------------
        public async Task<List<ProduccionResponseDto>> GetProduccionesAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/producciones");
            return await LeerRespuestaAsync<List<ProduccionResponseDto>>(response);
        }

        public async Task<ProduccionResponseDto?> GetProduccionAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/producciones/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await LeerRespuestaAsync<ProduccionResponseDto>(response);
        }

        public async Task CreateProduccionAsync(ProduccionCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/producciones", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task UpdateProduccionAsync(int id, ProduccionCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PutAsJsonAsync($"api/producciones/{id}", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task DeleteProduccionAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.DeleteAsync($"api/producciones/{id}");
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // PROYECTOS
        // ---------------------------------------------------
        public async Task<List<ProyectoResponseDto>> GetProyectosAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/proyectos");
            return await LeerRespuestaAsync<List<ProyectoResponseDto>>(response);
        }

        public async Task<List<ProyectoResponseDto>> GetProyectosPorProduccionAsync(int produccionId)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/proyectos/por-produccion/{produccionId}");
            return await LeerRespuestaAsync<List<ProyectoResponseDto>>(response);
        }

        public async Task<ProyectoResponseDto?> GetProyectoAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/proyectos/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await LeerRespuestaAsync<ProyectoResponseDto>(response);
        }

        public async Task CreateProyectoAsync(ProyectoCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/proyectos", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task UpdateProyectoAsync(int id, ProyectoUpdateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PutAsJsonAsync($"api/proyectos/{id}", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task DeleteProyectoAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.DeleteAsync($"api/proyectos/{id}");
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // LOCACIONES
        // ---------------------------------------------------
        public async Task<List<LocacionResponseDto>> GetLocacionesAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/locaciones");
            return await LeerRespuestaAsync<List<LocacionResponseDto>>(response);
        }

        public async Task<LocacionResponseDto?> GetLocacionAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/locaciones/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await LeerRespuestaAsync<LocacionResponseDto>(response);
        }

        public async Task CreateLocacionAsync(LocacionCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/locaciones", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task UpdateLocacionAsync(int id, LocacionCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PutAsJsonAsync($"api/locaciones/{id}", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task DeleteLocacionAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.DeleteAsync($"api/locaciones/{id}");
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // ESCENAS
        // ---------------------------------------------------
        public async Task<List<EscenaResponseDto>> GetEscenasAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/escenas");
            return await LeerRespuestaAsync<List<EscenaResponseDto>>(response);
        }

        public async Task<List<EscenaResponseDto>> GetEscenasPorProyectoAsync(int proyectoId)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/escenas/por-proyecto/{proyectoId}");
            return await LeerRespuestaAsync<List<EscenaResponseDto>>(response);
        }

        public async Task<EscenaResponseDto?> GetEscenaAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/escenas/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            return await LeerRespuestaAsync<EscenaResponseDto>(response);
        }

        public async Task CreateEscenaAsync(EscenaCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/escenas", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task UpdateEscenaAsync(int id, EscenaUpdateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PutAsJsonAsync($"api/escenas/{id}", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task DeleteEscenaAsync(int id)
        {
            AdjuntarToken();
            var response = await _http.DeleteAsync($"api/escenas/{id}");
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        // ---------------------------------------------------
        // RECURSOS (Equipos disponibles + Asignación)
        // ---------------------------------------------------
        public async Task<List<EquipoResponseDto>> GetEquiposDisponiblesAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/equipos/disponibles");
            return await LeerRespuestaAsync<List<EquipoResponseDto>>(response);
        }

        public async Task<List<AsignacionEquipoResponseDto>> GetAsignacionesPorEscenaAsync(int escenaId)
        {
            AdjuntarToken();
            var response = await _http.GetAsync($"api/asignacionequipos/por-escena/{escenaId}");
            return await LeerRespuestaAsync<List<AsignacionEquipoResponseDto>>(response);
        }

        public async Task AsignarEquipoAsync(AsignacionEquipoCreateDto dto)
        {
            AdjuntarToken();
            var response = await _http.PostAsJsonAsync("api/asignacionequipos", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }

        public async Task<List<UsuarioResponseDto>> GetUsuariosAsync()
        {
            AdjuntarToken();
            var response = await _http.GetAsync("api/usuarios");
            return await LeerRespuestaAsync<List<UsuarioResponseDto>>(response);
        }

        public async Task RegistrarUsuarioAsync(RegistroUsuarioDto dto)
        {
            AdjuntarToken(); // el registro de otros usuarios sí requiere estar logueado como Administrador
            var response = await _http.PostAsJsonAsync("api/auth/registro", dto);
            if (!response.IsSuccessStatusCode) await LanzarErrorAsync(response);
        }
    }
}
