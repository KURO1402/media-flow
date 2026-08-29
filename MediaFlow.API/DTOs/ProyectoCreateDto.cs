namespace MediaFlow.API.DTOs
{
    public class ProyectoCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int ProduccionId { get; set; }
    }
}
