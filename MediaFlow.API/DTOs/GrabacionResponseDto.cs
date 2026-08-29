namespace MediaFlow.API.DTOs
{
    public class GrabacionResponseDto
    {
        public int Id { get; set; }
        public string EscenaNumero { get; set; } = string.Empty;
        public string UsuarioNombre { get; set; } = string.Empty;
        public DateTime? FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
    }
}
