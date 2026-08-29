using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IEscenaService
    {
        Task<List<EscenaResponseDto>> GetAllAsync();
        Task<List<EscenaResponseDto>> GetByProyectoAsync(int proyectoId);
        Task<EscenaResponseDto?> GetByIdAsync(int id);
        Task<EscenaResponseDto> CreateAsync(EscenaCreateDto dto);
        Task<bool> UpdateAsync(int id, EscenaUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
