namespace MediaFlow.API.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        public ICollection<Produccion> ProduccionesResponsable { get; set; } = new List<Produccion>();
        public ICollection<Grabacion> Grabaciones { get; set; } = new List<Grabacion>();
        public ICollection<Incidencia> IncidenciasReportadas { get; set; } = new List<Incidencia>();
        public ICollection<Mantenimiento> MantenimientosRealizados { get; set; } = new List<Mantenimiento>();
    }
}
