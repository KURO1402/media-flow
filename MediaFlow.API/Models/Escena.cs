namespace MediaFlow.API.Models
{
    public class Escena
    {
        public int Id { get; set; }
        public string NumeroEscena { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaProgramada { get; set; }
        public EstadoEscena Estado { get; set; } = EstadoEscena.Programada;

        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }

        public int LocacionId { get; set; }
        public Locacion? Locacion { get; set; }

        public ICollection<AsignacionEquipo> AsignacionesEquipos { get; set; } = new List<AsignacionEquipo>();
        public ICollection<Grabacion> Grabaciones { get; set; } = new List<Grabacion>();
    }
}
