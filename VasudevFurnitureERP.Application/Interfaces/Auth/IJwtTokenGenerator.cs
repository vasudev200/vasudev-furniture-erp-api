using VasudevFurnitureERP.Domain.Entities;

namespace VasudevFurnitureERP.Application.Interfaces.Auth;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
