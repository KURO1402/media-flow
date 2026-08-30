using MediaFlow.API.DTOs;
namespace MediaFlow.API.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioResponseDto>> GetAllUsuariosAsync();
    }
}
