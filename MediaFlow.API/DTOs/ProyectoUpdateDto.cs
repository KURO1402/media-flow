using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class ProyectoUpdateDto : ProyectoCreateDto
    {
        public EstadoProyecto Estado { get; set; }
    }
}
