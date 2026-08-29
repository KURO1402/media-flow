using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IAsignacionEquipoService
    {
        Task<List<AsignacionEquipoResponseDto>> GetAllAsync();
        Task<List<AsignacionEquipoResponseDto>> GetByEscenaAsync(int escenaId);
        Task<AsignacionEquipoResponseDto> CreateAsync(AsignacionEquipoCreateDto dto);
        Task<bool> DevolverAsync(int id, AsignacionEquipoDevolucionDto dto);
    }
}
