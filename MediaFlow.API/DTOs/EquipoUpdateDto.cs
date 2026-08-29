using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class EquipoUpdateDto : EquipoCreateDto
    {
        public EstadoEquipo Estado { get; set; }
    }
}
