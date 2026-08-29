using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface ILocacionService
    {
        Task<List<LocacionResponseDto>> GetAllAsync();
        Task<LocacionResponseDto?> GetByIdAsync(int id);
        Task<LocacionResponseDto> CreateAsync(LocacionCreateDto dto);
        Task<bool> UpdateAsync(int id, LocacionUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
