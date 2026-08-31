using System.Linq;
using System.Net.Http.Json;
using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    // Resultado del intento de login, distinguiendo credenciales inválidas, error de
    // conexión y rol no permitido (antes todo caía en "credenciales incorrectas").
    public enum LoginStatus
    {
        Exitoso,
        CredencialesInvalidas,
        RolNoPermitido,
        ErrorDeConexion
    }

    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public TokenResponseDto? Token { get; set; }
        public string? Mensaje { get; set; }
    }

    public class AuthService
    {
        private readonly HttpClient _httpClient;

        // Roles permitidos para iniciar sesión en la app Móvil (ver README: Auth roles por app).
        private static readonly string[] RolesPermitidos = { "Administrador", "EquipoProduccion" };

        private const string ClaveToken = "jwt_token";
        private const string ClaveRol = "user_rol";
        private const string ClaveNombre = "user_nombre";
        private const string ClaveExpira = "user_token_expira";

        // BUG corregido: antes se creaba "new HttpClient()" aquí mismo, además del que
        // creaba cada uno de los otros servicios. Ahora se inyecta el HttpClient
        // compartido (singleton) registrado en MauiProgram, ya con BaseAddress/Timeout.
        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LoginResult> LoginAsync(string email, string password)
        {
            // BUG corregido: si el usuario escribe espacios extra en el email (muy común
            // al copiar/pegar en el teclado del celular), el login fallaba en silencio.
            email = email?.Trim() ?? string.Empty;

            var loginDto = new LoginDto { Email = email, Password = password };

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsJsonAsync("auth/login", loginDto);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                // BUG corregido: sin conexión o servidor caído, PostAsJsonAsync lanza una
                // excepción que antes no se atrapaba en ningún lado — la app se cerraba
                // sola al tocar "Ingresar". Ahora se informa al usuario en vez de crashear.
                return new LoginResult
                {
                    Status = LoginStatus.ErrorDeConexion,
                    Mensaje = "No se pudo conectar con el servidor. Verifica tu conexión."
                };
            }

            if (!response.IsSuccessStatusCode)
                return new LoginResult { Status = LoginStatus.CredencialesInvalidas };

            var resultado = await response.Content.ReadFromJsonAsync<TokenResponseDto>();

            if (resultado == null)
                return new LoginResult { Status = LoginStatus.CredencialesInvalidas };

            // El login en la API fue válido, pero solo Administrador y EquipoProduccion
            // pueden usar la app Móvil (Productor y TecnicoAV usan Web/Windows).
            if (!RolesPermitidos.Contains(resultado.Rol))
            {
                return new LoginResult { Status = LoginStatus.RolNoPermitido };
            }

            // Guardamos el token de forma segura para usarlo en las siguientes llamadas.
            // BUG corregido: antes no se guardaba "Expira", así que la app no tenía forma
            // de saber si la sesión venció sin antes hacer una llamada fallida a la API.
            await SecureStorage.Default.SetAsync(ClaveToken, resultado.Token);
            await SecureStorage.Default.SetAsync(ClaveRol, resultado.Rol);
            await SecureStorage.Default.SetAsync(ClaveNombre, resultado.NombreCompleto);
            await SecureStorage.Default.SetAsync(ClaveExpira, resultado.Expira.ToString("O"));

            return new LoginResult { Status = LoginStatus.Exitoso, Token = resultado };
        }

        // Devuelve el token solo si todavía no expiró; si expiró, limpia la sesión
        // y devuelve null para que la UI mande al usuario de vuelta al login en vez
        // de dejar que la llamada a la API falle con un 401 confuso.
        public async Task<string?> GetTokenAsync()
        {
            var expiraTexto = await SecureStorage.Default.GetAsync(ClaveExpira);

            if (!string.IsNullOrEmpty(expiraTexto) &&
                DateTime.TryParse(expiraTexto, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.RoundtripKind, out var expira))
            {
                // Ojo: "Expira" puede venir del servidor como UTC (con "Z") o como hora
                // local sin indicar zona, según cómo lo serialice la API. Se compara
                // contra el "ahora" que corresponda al mismo tipo para no dar falsos
                // positivos/negativos de expiración.
                var ahora = expira.Kind == DateTimeKind.Utc ? DateTime.UtcNow : DateTime.Now;
                if (expira <= ahora)
                {
                    Logout();
                    return null;
                }
            }

            return await SecureStorage.Default.GetAsync(ClaveToken);
        }

        public async Task<bool> HaySesionActivaAsync()
        {
            return !string.IsNullOrEmpty(await GetTokenAsync());
        }

        public async Task<string?> GetNombreAsync() => await SecureStorage.Default.GetAsync(ClaveNombre);

        public async Task<string?> GetRolAsync() => await SecureStorage.Default.GetAsync(ClaveRol);

        public void Logout()
        {
            SecureStorage.Default.RemoveAll();
        }
    }
}
