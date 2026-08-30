namespace MediaFlow.Movil.Models
{
    public class MaterialDto
    {
        public int Id { get; set; }
        public string TipoArchivo { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaArchivo { get; set; } = string.Empty;
        public decimal? TamanioMB { get; set; }
        public DateTime FechaCarga { get; set; }
    }
}