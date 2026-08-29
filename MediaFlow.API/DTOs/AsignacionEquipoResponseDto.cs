namespace MediaFlow.API.DTOs
{
    public class AsignacionEquipoResponseDto
    {
        public int Id { get; set; }
        public string EscenaNumero { get; set; } = string.Empty;
        public string EquipoNombre { get; set; } = string.Empty;
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
    }
}
