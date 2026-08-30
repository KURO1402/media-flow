using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class IncidenciaService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public IncidenciaService(AuthService authService)
        {
            _authService = authService;
            _httpClient = new HttpClient { BaseAddress = new Uri(ApiConfig.BaseUrl) };
        }

        private async Task PrepararHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<(bool Ok, string? Error)> ReportarAsync(int grabacionId, int tipo, int gravedad, string descripcion)
        {
            await PrepararHeaderAsync();
            var dto = new IncidenciaCreateDto { GrabacionId = grabacionId, Tipo = tipo, Gravedad = gravedad, Descripcion = descripcion };
            var response = await _httpClient.PostAsJsonAsync("incidencias", dto);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return (false, $"{(int)response.StatusCode}: {errorBody}");
            }
            return (true, null);
        }

        public async Task<List<IncidenciaDto>> GetPorGrabacionAsync(int grabacionId)
        {
            await PrepararHeaderAsync();
            var resultado = await _httpClient.GetFromJsonAsync<List<IncidenciaDto>>($"incidencias/por-grabacion/{grabacionId}");
            return resultado ?? new List<IncidenciaDto>();
        }
    }
}