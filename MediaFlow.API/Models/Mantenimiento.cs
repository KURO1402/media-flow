namespace MediaFlow.API.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        public DateTime FechaMantenimiento { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal? Costo { get; set; }

        public int? TecnicoResponsableId { get; set; }
        public Usuario? TecnicoResponsable { get; set; }

        public DateTime? ProximoMantenimiento { get; set; }
    }
}
