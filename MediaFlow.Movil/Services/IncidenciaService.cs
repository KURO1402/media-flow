using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class IncidenciaService : BaseApiService
    {
        public IncidenciaService(HttpClient httpClient, AuthService authService) : base(httpClient, authService) { }

        public Task<ApiResponse<IncidenciaDto>> ReportarAsync(int grabacionId, int tipo, int gravedad, string descripcion)
        {
            var dto = new IncidenciaCreateDto
            {
                GrabacionId = grabacionId,
                Tipo = tipo,
                Gravedad = gravedad,
                Descripcion = descripcion
            };
            return PostAsync<IncidenciaDto>("incidencias", dto);
        }

        public async Task<ApiResponse<List<IncidenciaDto>>> GetPorGrabacionAsync(int grabacionId)
        {
            var resultado = await GetAsync<List<IncidenciaDto>>($"incidencias/por-grabacion/{grabacionId}");

            if (resultado.Ok)
                resultado.Data ??= new List<IncidenciaDto>();

            return resultado;
        }
    }
}
