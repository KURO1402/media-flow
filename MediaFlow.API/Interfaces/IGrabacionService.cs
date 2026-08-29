using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IGrabacionService
    {
        Task<List<GrabacionResponseDto>> GetAllAsync();
        Task<List<GrabacionResponseDto>> GetByEscenaAsync(int escenaId);
        Task<GrabacionResponseDto?> GetByIdAsync(int id);
        Task<GrabacionResponseDto> IniciarAsync(int escenaId, int usuarioActualId);
        Task<bool> FinalizarAsync(int id, GrabacionFinalizarDto dto);
    }
}
