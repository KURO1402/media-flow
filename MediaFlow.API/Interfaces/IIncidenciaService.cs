using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IIncidenciaService
    {
        Task<List<IncidenciaResponseDto>> GetAllAsync();
        Task<List<IncidenciaResponseDto>> GetByGrabacionAsync(int grabacionId);
        Task<List<IncidenciaResponseDto>> GetPendientesAsync();
        Task<IncidenciaResponseDto> CreateAsync(IncidenciaCreateDto dto, int usuarioActualId);
        Task<bool> ResolverAsync(int id, IncidenciaResolverDto dto);
    }
}
