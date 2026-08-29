namespace MediaFlow.API.Models
{
    public class Grabacion
    {
        public int Id { get; set; }

        public int EscenaId { get; set; }
        public Escena? Escena { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime? FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public EstadoGrabacion Estado { get; set; } = EstadoGrabacion.Pendiente;
        public string? Observaciones { get; set; }

        public ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
        public ICollection<MaterialAudiovisual> MaterialesAudiovisuales { get; set; } = new List<MaterialAudiovisual>();
    }
}
