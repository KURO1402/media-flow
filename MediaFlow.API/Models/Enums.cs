namespace MediaFlow.API.Models
{
    public enum EstadoProyecto
    {
        Planificacion,
        EnProduccion,
        Finalizado,
        Cancelado
    }

    public enum EstadoEscena
    {
        Programada,
        EnGrabacion,
        Grabada,
        Cancelada
    }

    public enum EstadoGrabacion
    {
        Pendiente,
        EnCurso,
        Finalizada
    }

    public enum TipoEquipo
    {
        Camara,
        Microfono,
        Iluminacion,
        Otro
    }

    public enum EstadoEquipo
    {
        Disponible,
        Asignado,
        EnMantenimiento,
        Danado,
        DeBaja
    }

    public enum TipoIncidencia
    {
        Tecnica,
        Logistica,
        Seguridad,
        Otro
    }

    public enum GravedadIncidencia
    {
        Baja,
        Media,
        Alta,
        Critica
    }

    public enum TipoArchivo
    {
        Video,
        Audio,
        Imagen,
        Documento
    }
}
