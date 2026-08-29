namespace MediaFlow.API.Models
{
    public class Produccion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int UsuarioResponsableId { get; set; }
        public Usuario? UsuarioResponsable { get; set; }

        public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
    }
}
