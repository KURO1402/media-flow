namespace MediaFlow.API.DTOs
{
    public class MantenimientoResponseDto
    {
        public int Id { get; set; }
        public string EquipoNombre { get; set; } = string.Empty;
        public DateTime FechaMantenimiento { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal? Costo { get; set; }
        public string? TecnicoResponsableNombre { get; set; }
        public DateTime? ProximoMantenimiento { get; set; }
    }
}
