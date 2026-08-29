namespace MediaFlow.API.DTOs
{
    public class EscenaCreateDto
    {
        public string NumeroEscena { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaProgramada { get; set; }
        public int ProyectoId { get; set; }
        public int LocacionId { get; set; }
    }
}
