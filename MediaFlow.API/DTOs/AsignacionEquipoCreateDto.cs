namespace MediaFlow.API.DTOs
{
    public class AsignacionEquipoCreateDto
    {
        public int EscenaId { get; set; }
        public int EquipoId { get; set; }
        public string? Observaciones { get; set; }
    }
}
