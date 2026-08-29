namespace MediaFlow.API.DTOs
{
    public class MaterialAudiovisualResponseDto
    {
        public int Id { get; set; }
        public string TipoArchivo { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaArchivo { get; set; } = string.Empty;
        public decimal? TamanioMB { get; set; }
        public TimeSpan? Duracion { get; set; }
        public DateTime FechaCarga { get; set; }
    }
}
