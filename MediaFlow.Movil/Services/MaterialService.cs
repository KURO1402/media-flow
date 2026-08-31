using MediaFlow.Movil.Models;

namespace MediaFlow.Movil.Services
{
    public class MaterialService : BaseApiService
    {
        public MaterialService(HttpClient httpClient, AuthService authService) : base(httpClient, authService) { }

        public Task<ApiResponse<MaterialDto>> RegistrarAsync(int grabacionId, int tipo, string nombre, string ruta, decimal? tamanioMB)
        {
            var dto = new MaterialCreateDto
            {
                GrabacionId = grabacionId,
                TipoArchivo = tipo,
                NombreArchivo = nombre,
                RutaArchivo = ruta,
                TamanioMB = tamanioMB
            };
            return PostAsync<MaterialDto>("materialaudiovisual", dto);
        }

        public async Task<ApiResponse<List<MaterialDto>>> GetPorGrabacionAsync(int grabacionId)
        {
            var resultado = await GetAsync<List<MaterialDto>>($"materialaudiovisual/por-grabacion/{grabacionId}");

            if (resultado.Ok)
                resultado.Data ??= new List<MaterialDto>();

            return resultado;
        }
    }
}
