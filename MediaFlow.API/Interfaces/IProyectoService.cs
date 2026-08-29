using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IProyectoService
    {
        Task<List<ProyectoResponseDto>> GetAllAsync();
        Task<List<ProyectoResponseDto>> GetByProduccionAsync(int produccionId);
        Task<ProyectoResponseDto?> GetByIdAsync(int id);
        Task<ProyectoResponseDto> CreateAsync(ProyectoCreateDto dto);
        Task<bool> UpdateAsync(int id, ProyectoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
