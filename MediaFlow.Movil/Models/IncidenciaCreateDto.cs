namespace MediaFlow.Movil.Models
{
    public class IncidenciaCreateDto
    {
        public int GrabacionId { get; set; }
        public int Tipo { get; set; }
        public int Gravedad { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        // Nota: no se envía UsuarioReportaId. La API lo toma del claim del JWT (ver README),
        // así que mandarlo desde el cliente era código muerto que nunca se llenaba.
    }
}