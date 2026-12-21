using API_Back_END.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class AuthService(AppDbContext dbContext) : IAuthService
{
    public async Task<SesionUsuario?> AutenticarAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var usuario = await CargarUsuario(email, cancellationToken);
        if (usuario is null || usuario.Estado != UsuarioService.EstadoActivo ||
            !PasswordHashService.Verificar(password, usuario.PasswordHash))
            return null;
        return Mapear(usuario);
    }

    public async Task<SesionUsuario?> ObtenerSesionAsync(string email, CancellationToken cancellationToken = default)
    {
        var usuario = await CargarUsuario(email, cancellationToken);
        return usuario is null ? null : Mapear(usuario);
    }

    public async Task<bool> TienePermisoAsync(string email, string permiso, CancellationToken cancellationToken = default) =>
        await dbContext.Usuarios.AsNoTracking()
            .Where(usuario => usuario.Email == email && usuario.Estado == UsuarioService.EstadoActivo)
            .SelectMany(usuario => usuario.Roles)
            .SelectMany(usuarioRol => usuarioRol.Rol.Permisos)
            .AnyAsync(rolPermiso => rolPermiso.Permiso.Codigo == permiso, cancellationToken);

    private Task<API_Back_END.Infrastructure.Entities.UsuarioEntity?> CargarUsuario(string email, CancellationToken cancellationToken) =>
        dbContext.Usuarios.AsNoTracking()
            .Include(usuario => usuario.Roles).ThenInclude(usuarioRol => usuarioRol.Rol)
                .ThenInclude(rol => rol.Permisos).ThenInclude(rolPermiso => rolPermiso.Permiso)
            .FirstOrDefaultAsync(usuario => usuario.Email == email, cancellationToken);

    private static SesionUsuario Mapear(API_Back_END.Infrastructure.Entities.UsuarioEntity usuario)
    {
        var roles = usuario.Roles.Select(usuarioRol => usuarioRol.Rol.Nombre).ToList();
        var permisos = usuario.Roles.SelectMany(usuarioRol => usuarioRol.Rol.Permisos)
            .Select(rolPermiso => rolPermiso.Permiso.Codigo)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        return new SesionUsuario(usuario.Email, usuario.Nombre, roles, permisos);
    }
}
