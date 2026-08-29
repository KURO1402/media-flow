using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IEquipoService
    {
        Task<List<EquipoResponseDto>> GetAllAsync();
        Task<List<EquipoResponseDto>> GetDisponiblesAsync();
        Task<EquipoResponseDto?> GetByIdAsync(int id);
        Task<EquipoResponseDto> CreateAsync(EquipoCreateDto dto);
        Task<bool> UpdateAsync(int id, EquipoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
