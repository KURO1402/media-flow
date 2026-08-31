using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class GrabacionService : BaseApiService
    {
        public GrabacionService(HttpClient httpClient, AuthService authService) : base(httpClient, authService) { }

        public Task<ApiResponse<GrabacionDto>> IniciarAsync(int escenaId) =>
            PostAsync<GrabacionDto>($"grabaciones/iniciar/{escenaId}", new { });

        public Task<ApiResponse<bool>> FinalizarAsync(int grabacionId, string? observaciones) =>
            PatchAsync($"grabaciones/{grabacionId}/finalizar", new { Observaciones = observaciones });

        public async Task<ApiResponse<List<GrabacionDto>>> GetPorEscenaAsync(int escenaId)
        {
            var resultado = await GetAsync<List<GrabacionDto>>($"grabaciones/por-escena/{escenaId}");

            if (resultado.Ok)
                resultado.Data ??= new List<GrabacionDto>();

            return resultado;
        }
    }
}
