using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };
        }

        public async Task<TokenResponseDto?> LoginAsync(string email, string password)
        {
            var loginDto = new LoginDto { Email = email, Password = password };

            var response = await _httpClient.PostAsJsonAsync("auth/login", loginDto);

            if (!response.IsSuccessStatusCode)
                return null;

            var resultado = await response.Content.ReadFromJsonAsync<TokenResponseDto>();

            if (resultado != null)
            {
                // Guardamos el token de forma segura para usarlo en las siguientes llamadas
                await SecureStorage.Default.SetAsync("jwt_token", resultado.Token);
                await SecureStorage.Default.SetAsync("user_rol", resultado.Rol);
                await SecureStorage.Default.SetAsync("user_nombre", resultado.NombreCompleto);
            }

            return resultado;
        }

        public async Task<string?> GetTokenAsync()
        {
            return await SecureStorage.Default.GetAsync("jwt_token");
        }

        public void Logout()
        {
            SecureStorage.Default.RemoveAll();
        }
    }
}