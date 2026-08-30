using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class GrabacionService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public GrabacionService(AuthService authService)
        {
            _authService = authService;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };
        }

        private async Task PrepararHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<(GrabacionDto? Resultado, string? Error)> IniciarAsync(int escenaId)
        {
            await PrepararHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"grabaciones/iniciar/{escenaId}", new { });

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return (null, $"{(int)response.StatusCode}: {errorBody}");
            }

            var resultado = await response.Content.ReadFromJsonAsync<GrabacionDto>();
            return (resultado, null);
        }

        public async Task<bool> FinalizarAsync(int grabacionId, string? observaciones)
        {
            await PrepararHeaderAsync();
            var body = new { Observaciones = observaciones };
            var response = await _httpClient.PatchAsync($"grabaciones/{grabacionId}/finalizar",
                JsonContent.Create(body));

            return response.IsSuccessStatusCode;
        }

        public async Task<List<GrabacionDto>> GetPorEscenaAsync(int escenaId)
        {
            await PrepararHeaderAsync();
            var resultado = await _httpClient.GetFromJsonAsync<List<GrabacionDto>>($"grabaciones/por-escena/{escenaId}");
            return resultado ?? new List<GrabacionDto>();
        }
    }
}