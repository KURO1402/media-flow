namespace MediaFlow.API.DTOs
{
    public class LocacionCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Ciudad { get; set; }
        public string? Contacto { get; set; }
        public string? TelefonoContacto { get; set; }
    }
}
