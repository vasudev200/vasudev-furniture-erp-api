using Microsoft.Extensions.DependencyInjection;
using VasudevFurnitureERP.Application.Interfaces.Auth;
using VasudevFurnitureERP.Infrastructure.Services.Auth;

namespace VasudevFurnitureERP.Infrastructure.DependencyInject;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IUserContext, UserContext>();

        return services;
    }
}