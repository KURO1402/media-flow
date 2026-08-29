using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class IncidenciaCreateDto
    {
        public int GrabacionId { get; set; }
        public TipoIncidencia Tipo { get; set; }
        public GravedadIncidencia Gravedad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int UsuarioReportaId { get; set; }
    }
}
