namespace MediaFlow.API.DTOs
{
    public class EquipoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? NumeroSerie { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaAdquisicion { get; set; }
    }
}
