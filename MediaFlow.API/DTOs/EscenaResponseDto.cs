namespace MediaFlow.API.DTOs
{
    public class EscenaResponseDto
    {
        public int Id { get; set; }
        public string NumeroEscena { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaProgramada { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string ProyectoNombre { get; set; } = string.Empty;
        public string LocacionNombre { get; set; } = string.Empty;
    }
}
