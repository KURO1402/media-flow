namespace MediaFlow.API.DTOs
{
    public class MantenimientoCreateDto
    {
        public int EquipoId { get; set; }
        public DateTime FechaMantenimiento { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal? Costo { get; set; }
        public int? TecnicoResponsableId { get; set; }
        public DateTime? ProximoMantenimiento { get; set; }
    }
}
