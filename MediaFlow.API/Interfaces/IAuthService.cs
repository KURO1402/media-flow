using MediaFlow.API.DTOs;

namespace MediaFlow.API.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> RegistrarAsync(RegistroUsuarioDto dto);
        Task<TokenResponseDto> LoginAsync(LoginDto dto);
    }
}
