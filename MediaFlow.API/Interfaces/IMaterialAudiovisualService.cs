using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IMaterialAudiovisualService
    {
        Task<List<MaterialAudiovisualResponseDto>> GetByGrabacionAsync(int grabacionId);
        Task<MaterialAudiovisualResponseDto> CreateAsync(MaterialAudiovisualCreateDto dto);
    }
}
