using API_Back_END.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class RolesService(AppDbContext dbContext) : IRolesService
{
    public async Task<IReadOnlyList<Rol>> ObtenerTodosAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Roles.AsNoTracking()
            .Include(rol => rol.Permisos).ThenInclude(rolPermiso => rolPermiso.Permiso)
            .OrderBy(rol => rol.Nombre)
            .Select(rol => new Rol(rol.Id, rol.Nombre,
                rol.Permisos.Select(rolPermiso => rolPermiso.Permiso.Codigo).OrderBy(codigo => codigo).ToList()))
            .ToListAsync(cancellationToken);
}
