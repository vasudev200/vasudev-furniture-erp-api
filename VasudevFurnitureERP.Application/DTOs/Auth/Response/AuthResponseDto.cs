namespace VasudevFurnitureERP.Application.DTOs.Auth.Response;

public class AuthResponseDto
{
    public long UserId { get; set; }

    public string Token { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
