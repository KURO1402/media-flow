namespace MediaFlow.API.Models
{
    public class AsignacionEquipo
    {
        public int Id { get; set; }

        public int EscenaId { get; set; }
        public Escena? Escena { get; set; }

        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
    }
}
