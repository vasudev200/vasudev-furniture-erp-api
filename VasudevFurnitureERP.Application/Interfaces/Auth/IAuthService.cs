using VasudevFurnitureERP.Application.DTOs.Auth.Request;
using VasudevFurnitureERP.Application.DTOs.Auth.Response;

namespace VasudevFurnitureERP.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
