namespace MediaFlow.API.Models
{
    public class Incidencia
    {
        public int Id { get; set; }

        public int GrabacionId { get; set; }
        public Grabacion? Grabacion { get; set; }

        public TipoIncidencia Tipo { get; set; }
        public GravedadIncidencia Gravedad { get; set; } = GravedadIncidencia.Media;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaReporte { get; set; } = DateTime.UtcNow;
        public bool Resuelta { get; set; } = false;

        public int UsuarioReportaId { get; set; }
        public Usuario? UsuarioReporta { get; set; }
    }
}
