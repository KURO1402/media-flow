namespace MediaFlow.API.DTOs
{
    public class IncidenciaResponseDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Gravedad { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaReporte { get; set; }
        public bool Resuelta { get; set; }
        public string UsuarioReportaNombre { get; set; } = string.Empty;
    }
}
