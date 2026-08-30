namespace MediaFlow.Movil.Models
{
    public class IncidenciaCreateDto
    {
        public int GrabacionId { get; set; }
        public int Tipo { get; set; }
        public int Gravedad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int UsuarioReportaId { get; set; }
    }
}