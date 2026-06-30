namespace MiddleAspNet.Modules.Auth;

using MiddleAspNet.Modules.Auth.Interfaces;
using MiddleAspNet.Modules.Auth.Serivices;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}