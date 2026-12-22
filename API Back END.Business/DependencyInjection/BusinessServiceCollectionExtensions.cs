using API_Back_END.Business.Services;
using API_Back_END.Infrastructure.Data;
using API_Back_END.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API_Back_END.Business.DependencyInjection;

public static class BusinessServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioActual, UsuarioActual>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IRolesService, RolesService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IDiscoService, DiscoService>();
        services.AddScoped<IResultadoService, ResultadoService>();
        services.AddScoped<IClasificacionService, ClasificacionService>();
        services.AddScoped<IMantenimientoDatosService, MantenimientoDatosService>();
        services.AddScoped<IAuthService, AuthService>();
        services.Configure<PasswordHasherOptions>(options =>
        {
            options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3;
            options.IterationCount = 210_000;
        });
        services.AddScoped<IPasswordHasher<UsuarioEntity>, PasswordHasher<UsuarioEntity>>();
        return services;
    }
}
