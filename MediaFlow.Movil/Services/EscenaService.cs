using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class EscenaService : BaseApiService
    {
        public EscenaService(HttpClient httpClient, AuthService authService) : base(httpClient, authService) { }

        public async Task<ApiResponse<List<EscenaDto>>> GetEscenasAsync()
        {
            var resultado = await GetAsync<List<EscenaDto>>("escenas");

            // BUG corregido: si la API devuelve una lista vacía o null, el binding de la
            // CollectionView debe recibir una lista vacía, nunca null.
            if (resultado.Ok)
                resultado.Data ??= new List<EscenaDto>();

            return resultado;
        }
    }
}
