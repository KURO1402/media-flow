namespace MediaFlow.API.DTOs
{
    public class LocacionResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Ciudad { get; set; }
        public string? Contacto { get; set; }
        public string? TelefonoContacto { get; set; }
    }
}
