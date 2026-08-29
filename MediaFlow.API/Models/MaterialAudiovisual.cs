namespace MediaFlow.API.Models
{
    public class MaterialAudiovisual
    {
        public int Id { get; set; }

        public int GrabacionId { get; set; }
        public Grabacion? Grabacion { get; set; }

        public TipoArchivo TipoArchivo { get; set; }
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaArchivo { get; set; } = string.Empty;
        public decimal? TamanioMB { get; set; }
        public TimeSpan? Duracion { get; set; }
        public DateTime FechaCarga { get; set; } = DateTime.UtcNow;
    }
}
