using API_Back_END.Infrastructure.Data;
using API_Back_END.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace API_Back_END.Business.Services;

public sealed class UsuarioService(
    AppDbContext dbContext,
    IPasswordHasher<UsuarioEntity> passwordHasher) : IUsuarioService
{
    public const string EstadoActivo = "Activo";

    public async Task<IReadOnlyList<Usuario>> ObtenerTodosAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Usuarios.AsNoTracking()
            .Include(usuario => usuario.Roles).ThenInclude(usuarioRol => usuarioRol.Rol)
            .OrderBy(usuario => usuario.Email)
            .Select(usuario => new Usuario(usuario.Id, usuario.Email, usuario.Nombre, usuario.Estado,
                usuario.Roles.Select(usuarioRol => usuarioRol.Rol.Nombre).ToList()))
            .ToListAsync(cancellationToken);

    public async Task<Usuario?> BuscarAsync(string email, CancellationToken cancellationToken = default)
    {
        var entidad = await dbContext.Usuarios.AsNoTracking()
            .Include(usuario => usuario.Roles).ThenInclude(usuarioRol => usuarioRol.Rol)
            .FirstOrDefaultAsync(usuario => usuario.Email == email, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<Resultado<Usuario>> CrearAsync(CrearUsuario solicitud, CancellationToken cancellationToken = default)
    {
        var email = solicitud.Email.Trim();
        if (!new EmailAddressAttribute().IsValid(email) || email.Length > 320 ||
            string.IsNullOrWhiteSpace(solicitud.Nombre) || solicitud.Nombre.Length > 150 ||
            !PasswordValida(solicitud.Password) || !EstadoValido(solicitud.Estado))
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Email, nombre, contraseña y estado son obligatorios.");

        if (await dbContext.Usuarios.AnyAsync(usuario => usuario.Email == email, cancellationToken))
            return new(ResultadoEstado.Conflicto, Mensaje: "El usuario ya existe.");

        var roles = await ObtenerRolesSolicitados(solicitud.Roles, cancellationToken);
        if (roles is null)
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Uno o más roles no existen.");

        var usuario = new UsuarioEntity
        {
            Email = email,
            Nombre = solicitud.Nombre.Trim(),
            Estado = NormalizarEstado(solicitud.Estado),
            Roles = roles.Select(rol => new UsuarioRolEntity { Rol = rol }).ToList()
        };
        usuario.PasswordHash = passwordHasher.HashPassword(usuario, solicitud.Password);
        dbContext.Usuarios.Add(usuario);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoEstado.Correcto, Mapear(usuario));
    }

    public async Task<Resultado<Usuario>> ActualizarAsync(string email, ActualizarUsuario solicitud, CancellationToken cancellationToken = default)
    {
        var usuario = await dbContext.Usuarios.Include(entidad => entidad.Roles)
            .ThenInclude(usuarioRol => usuarioRol.Rol)
            .FirstOrDefaultAsync(entidad => entidad.Email == email, cancellationToken);
        if (usuario is null)
            return new(ResultadoEstado.NoEncontrado);
        if (string.IsNullOrWhiteSpace(solicitud.Nombre) || solicitud.Nombre.Length > 150 ||
            !EstadoValido(solicitud.Estado) ||
            (solicitud.Password is not null && solicitud.Password.Length > 0 && !PasswordValida(solicitud.Password)))
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Nombre y estado son obligatorios.");

        var roles = await ObtenerRolesSolicitados(solicitud.Roles, cancellationToken);
        if (roles is null)
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Uno o más roles no existen.");

        usuario.Nombre = solicitud.Nombre.Trim();
        usuario.Estado = NormalizarEstado(solicitud.Estado);
        if (!string.IsNullOrWhiteSpace(solicitud.Password))
            usuario.PasswordHash = passwordHasher.HashPassword(usuario, solicitud.Password);

        var idsSolicitados = roles.Select(rol => rol.Id).ToHashSet();
        var relacionesAEliminar = usuario.Roles.Where(usuarioRol => !idsSolicitados.Contains(usuarioRol.RolId)).ToList();
        dbContext.UsuariosRoles.RemoveRange(relacionesAEliminar);
        foreach (var relacion in relacionesAEliminar)
            usuario.Roles.Remove(relacion);
        foreach (var rol in roles.Where(rol => usuario.Roles.All(usuarioRol => usuarioRol.RolId != rol.Id)))
            usuario.Roles.Add(new UsuarioRolEntity { UsuarioId = usuario.Id, RolId = rol.Id, Rol = rol });
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoEstado.Correcto, Mapear(usuario));
    }

    public async Task<bool> EliminarAsync(string email, CancellationToken cancellationToken = default)
    {
        var usuario = await dbContext.Usuarios.FirstOrDefaultAsync(entidad => entidad.Email == email, cancellationToken);
        if (usuario is null)
            return false;
        dbContext.Usuarios.Remove(usuario);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<ResultadoEstado> CambiarPasswordAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (!PasswordValida(password))
            return ResultadoEstado.DatosInvalidos;

        var usuario = await dbContext.Usuarios.FirstOrDefaultAsync(entidad => entidad.Email == email, cancellationToken);
        if (usuario is null)
            return ResultadoEstado.NoEncontrado;

        usuario.PasswordHash = passwordHasher.HashPassword(usuario, password);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ResultadoEstado.Correcto;
    }

    private async Task<List<RolEntity>?> ObtenerRolesSolicitados(IEnumerable<string>? nombres, CancellationToken cancellationToken)
    {
        if (nombres is null || nombres.Count() is < 1 or > 20 || nombres.Any(nombre =>
                string.IsNullOrWhiteSpace(nombre) || nombre.Length > 80))
            return null;
        var solicitados = nombres.Select(nombre => nombre.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (solicitados.Count == 0)
            return null;
        var roles = await dbContext.Roles.Where(rol => solicitados.Contains(rol.Nombre)).ToListAsync(cancellationToken);
        return roles.Count == solicitados.Count ? roles : null;
    }

    private static bool PasswordValida(string? password) =>
        !string.IsNullOrWhiteSpace(password) && password.Length is >= 12 and <= 128;

    private static bool EstadoValido(string? estado) =>
        string.Equals(estado, "Activo", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(estado, "Inactivo", StringComparison.OrdinalIgnoreCase);

    private static string NormalizarEstado(string estado) =>
        string.Equals(estado.Trim(), "Activo", StringComparison.OrdinalIgnoreCase) ? "Activo" : "Inactivo";

    private static Usuario Mapear(UsuarioEntity usuario) => new(
        usuario.Id, usuario.Email, usuario.Nombre, usuario.Estado,
        usuario.Roles.Select(usuarioRol => usuarioRol.Rol.Nombre).ToList());
}
