namespace MediaFlow.API.Models
{
    public class Proyecto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public EstadoProyecto Estado { get; set; } = EstadoProyecto.Planificacion;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int ProduccionId { get; set; }
        public Produccion? Produccion { get; set; }

        public ICollection<Escena> Escenas { get; set; } = new List<Escena>();
    }
}
