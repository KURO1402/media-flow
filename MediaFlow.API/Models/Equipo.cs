namespace MediaFlow.API.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public TipoEquipo Tipo { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? NumeroSerie { get; set; }
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;
        public DateTime FechaAdquisicion { get; set; }

        public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();
        public ICollection<AsignacionEquipo> AsignacionesEquipos { get; set; } = new List<AsignacionEquipo>();
    }
}
