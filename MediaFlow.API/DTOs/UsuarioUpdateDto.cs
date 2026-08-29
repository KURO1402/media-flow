namespace MediaFlow.API.DTOs
{
    public class UsuarioUpdateDto
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public int RolId { get; set; }
    }
}
