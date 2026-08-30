using System.ComponentModel.DataAnnotations;

namespace MediaFlow.WEB.Models
{
    // =========================================================
    // AUTH
    // =========================================================
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class TokenResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    // =========================================================
    // PRODUCCIONES
    // =========================================================
    public class ProduccionCreateDto
    {
        [Required, StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        public int UsuarioResponsableId { get; set; }
    }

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

    // =========================================================
    // PROYECTOS
    // =========================================================
    public class ProyectoCreateDto
    {
        [Required, StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una producción")]
        public int ProduccionId { get; set; }
    }

    public class ProyectoUpdateDto : ProyectoCreateDto
    {
        public string Estado { get; set; } = "Planificacion";
    }

    public class ProyectoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string ProduccionNombre { get; set; } = string.Empty;
        public int CantidadEscenas { get; set; }
    }

    // =========================================================
    // LOCACIONES
    // =========================================================
    public class LocacionCreateDto
    {
        [Required, StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Ciudad { get; set; }

        [StringLength(100)]
        public string? Contacto { get; set; }

        [StringLength(20)]
        public string? TelefonoContacto { get; set; }
    }

    public class LocacionResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Ciudad { get; set; }
        public string? Contacto { get; set; }
        public string? TelefonoContacto { get; set; }
    }

    // =========================================================
    // ESCENAS
    // =========================================================
    public class EscenaCreateDto
    {
        [Required, StringLength(20)]
        public string NumeroEscena { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime FechaProgramada { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Debe seleccionar un proyecto")]
        public int ProyectoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una locación")]
        public int LocacionId { get; set; }
    }

    public class EscenaUpdateDto : EscenaCreateDto
    {
        public string Estado { get; set; } = "Programada";
    }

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

    // =========================================================
    // EQUIPOS (solo lectura desde Web)
    // =========================================================
    public class EquipoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    // =========================================================
    // ASIGNACION_EQUIPOS (Recursos)
    // =========================================================
    public class AsignacionEquipoCreateDto
    {
        [Required]
        public int EscenaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un equipo")]
        public int EquipoId { get; set; }

        [StringLength(300)]
        public string? Observaciones { get; set; }
    }

    public class AsignacionEquipoResponseDto
    {
        public int Id { get; set; }
        public string EscenaNumero { get; set; } = string.Empty;
        public string EquipoNombre { get; set; } = string.Empty;
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
    }

    // =========================================================
    // Error genérico devuelto por la API
    // =========================================================
    public class ApiErrorDto
    {
        public string? Mensaje { get; set; }
    }

    public class UsuarioResponseDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public string RolNombre { get; set; } = string.Empty;
    }

    public class RegistroUsuarioDto
    {
        [Required, StringLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona un rol")]
        public int RolId { get; set; }
    }
}
