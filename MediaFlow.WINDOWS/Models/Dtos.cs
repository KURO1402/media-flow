namespace MediaFlow.WINDOWS.Models
{
    // =========================================================
    // AUTH
    // =========================================================
    public class TokenResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    // =========================================================
    // EQUIPOS
    // =========================================================
    public class EquipoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? NumeroSerie { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaAdquisicion { get; set; }
    }

    public class EquipoCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = "Camara"; // Camara | Microfono | Iluminacion | Otro
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? NumeroSerie { get; set; }
        public DateTime FechaAdquisicion { get; set; } = DateTime.Today;
    }

    public class EquipoUpdateDto : EquipoCreateDto
    {
        public string Estado { get; set; } = "Disponible"; // Disponible | Asignado | EnMantenimiento | Danado | DeBaja
    }

    // =========================================================
    // MANTENIMIENTOS
    // =========================================================
    public class MantenimientoResponseDto
    {
        public int Id { get; set; }
        public string EquipoNombre { get; set; } = string.Empty;
        public DateTime FechaMantenimiento { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal? Costo { get; set; }
        public string? TecnicoResponsableNombre { get; set; }
        public DateTime? ProximoMantenimiento { get; set; }
    }

    public class MantenimientoCreateDto
    {
        public int EquipoId { get; set; }
        public DateTime FechaMantenimiento { get; set; } = DateTime.Today;
        public string Descripcion { get; set; } = string.Empty;
        public decimal? Costo { get; set; }
        public int? TecnicoResponsableId { get; set; }
        public DateTime? ProximoMantenimiento { get; set; }
    }

    // =========================================================
    // ASIGNACION_EQUIPOS
    // =========================================================
    public class AsignacionEquipoResponseDto
    {
        public int Id { get; set; }
        public string EscenaNumero { get; set; } = string.Empty;
        public string EquipoNombre { get; set; } = string.Empty;
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
    }

    public class AsignacionEquipoDevolucionDto
    {
        public DateTime FechaDevolucion { get; set; } = DateTime.Now;
        public string? Observaciones { get; set; }
    }

    // =========================================================
    // INCIDENCIAS PENDIENTES (Móvil -> Windows)
    // =========================================================
    public class IncidenciaResponseDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Gravedad { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaReporte { get; set; }
        public bool Resuelta { get; set; }
        public string UsuarioReportaNombre { get; set; } = string.Empty;
    }

    public class IncidenciaResolverDto
    {
        public bool Resuelta { get; set; } = true;
    }

    // =========================================================
    // Error genérico devuelto por la API
    // =========================================================
    public class ApiErrorDto
    {
        public string? Mensaje { get; set; }
    }
}
