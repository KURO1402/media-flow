using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class EscenaUpdateDto : EscenaCreateDto
    {
        public EstadoEscena Estado { get; set; }
    }
}
