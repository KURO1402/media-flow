namespace MediaFlow.API.DTOs
{
    public class ProyectoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string ProduccionNombre { get; set; } = string.Empty;
        public int CantidadEscenas { get; set; }
    }
}
