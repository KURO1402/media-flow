namespace MediaFlow.Movil.Models
{
    public class MaterialCreateDto
    {
        public int GrabacionId { get; set; }
        public int TipoArchivo { get; set; } // 0=Video, 1=Audio, 2=Imagen, 3=Documento
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaArchivo { get; set; } = string.Empty;
        public decimal? TamanioMB { get; set; }
    }
}