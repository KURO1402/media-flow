using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class EscenaService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public EscenaService(AuthService authService)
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

        public async Task<List<EscenaDto>> GetEscenasAsync()
        {
            await PrepararHeaderAsync();
            var resultado = await _httpClient.GetFromJsonAsync<List<EscenaDto>>("escenas");
            return resultado ?? new List<EscenaDto>();
        }
    }
}