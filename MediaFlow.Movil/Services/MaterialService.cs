using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class MaterialService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public MaterialService(AuthService authService)
        {
            _authService = authService;
            _httpClient = new HttpClient { BaseAddress = new Uri(ApiConfig.BaseUrl) };
        }

        private async Task PrepararHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<(bool Ok, string? Error)> RegistrarAsync(int grabacionId, int tipo, string nombre, string ruta, decimal? tamanioMB)
        {
            await PrepararHeaderAsync();
            var dto = new MaterialCreateDto { GrabacionId = grabacionId, TipoArchivo = tipo, NombreArchivo = nombre, RutaArchivo = ruta, TamanioMB = tamanioMB };
            var response = await _httpClient.PostAsJsonAsync("materialaudiovisual", dto);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return (false, $"{(int)response.StatusCode}: {errorBody}");
            }
            return (true, null);
        }

        public async Task<List<MaterialDto>> GetPorGrabacionAsync(int grabacionId)
        {
            await PrepararHeaderAsync();
            var resultado = await _httpClient.GetFromJsonAsync<List<MaterialDto>>($"materialaudiovisual/por-grabacion/{grabacionId}");
            return resultado ?? new List<MaterialDto>();
        }
    }
}