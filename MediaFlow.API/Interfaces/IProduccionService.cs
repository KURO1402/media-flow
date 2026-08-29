using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IProduccionService
    {
        Task<List<ProduccionResponseDto>> GetAllAsync();
        Task<ProduccionResponseDto?> GetByIdAsync(int id);
        Task<ProduccionResponseDto> CreateAsync(ProduccionCreateDto dto, int usuarioActualId, bool esAdministrador);
        Task<bool> UpdateAsync(int id, ProduccionUpdateDto dto, int usuarioActualId, bool esAdministrador);
        Task<bool> DeleteAsync(int id);
    }
}
