using System.Text.Json;

namespace MediaFlow.WINDOWS.Services
{
    // Guarda en memoria el JWT y los datos del usuario logueado mientras
    // la app está abierta. No hay "sesión web": es escritorio de un solo usuario.
    public static class SesionActual
    {
        public static string Token { get; private set; } = string.Empty;
        public static string NombreCompleto { get; private set; } = string.Empty;
        public static string Rol { get; private set; } = string.Empty;
        public static int UsuarioId { get; private set; }

        public static bool EstaAutenticado => !string.IsNullOrEmpty(Token);

        public static void Iniciar(string token, string nombreCompleto, string rol)
        {
            Token = token;
            NombreCompleto = nombreCompleto;
            Rol = rol;
            UsuarioId = ExtraerUsuarioIdDelToken(token);
        }

        public static void CerrarSesion()
        {
            Token = string.Empty;
            NombreCompleto = string.Empty;
            Rol = string.Empty;
            UsuarioId = 0;
        }

        // Decodifica el payload del JWT (sin validar firma, eso ya lo hizo la API)
        // solo para leer el claim "sub" y saber el Id del usuario logueado.
        // Se usa para completar TecnicoResponsableId al registrar un mantenimiento.
        private static int ExtraerUsuarioIdDelToken(string token)
        {
            try
            {
                var partes = token.Split('.');
                if (partes.Length < 2) return 0;

                var payload = partes[1];
                payload = payload.Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }

                var bytes = Convert.FromBase64String(payload);
                var json = System.Text.Encoding.UTF8.GetString(bytes);
                using var documento = JsonDocument.Parse(json);

                if (documento.RootElement.TryGetProperty("sub", out var subElement))
                    return int.Parse(subElement.GetString() ?? "0");

                return 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
