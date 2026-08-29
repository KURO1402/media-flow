namespace MediaFlow.API.DTOs
{
    public class ProduccionResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string UsuarioResponsableNombre { get; set; } = string.Empty;
        public int CantidadProyectos { get; set; }
    }
}
