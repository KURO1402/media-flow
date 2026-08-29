using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IMantenimientoService
    {
        Task<List<MantenimientoResponseDto>> GetAllAsync();
        Task<List<MantenimientoResponseDto>> GetByEquipoAsync(int equipoId);
        Task<MantenimientoResponseDto> CreateAsync(MantenimientoCreateDto dto);
        Task<bool> FinalizarAsync(int id);
    }
}
