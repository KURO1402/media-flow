namespace MediaFlow.API.Models
{
    public class Locacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Ciudad { get; set; }
        public string? Contacto { get; set; }
        public string? TelefonoContacto { get; set; }

        public ICollection<Escena> Escenas { get; set; } = new List<Escena>();
    }
}
