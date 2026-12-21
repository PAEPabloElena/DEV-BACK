using API_Back_END.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class MenuService(AppDbContext dbContext) : IMenuService
{
    public async Task<IReadOnlyList<MenuItem>> ObtenerTodosAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Menus.AsNoTracking().OrderBy(menu => menu.Orden)
            .Select(menu => new MenuItem(menu.Id, menu.Nombre, menu.Ruta)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SubmenuItem>?> ObtenerSubmenusAsync(string menuId, CancellationToken cancellationToken = default)
    {
        var existe = await dbContext.Menus.AnyAsync(menu => menu.Id == menuId, cancellationToken);
        if (!existe)
            return null;
        return await dbContext.MenusSub.AsNoTracking().Where(submenu => submenu.MenuId == menuId)
            .OrderBy(submenu => submenu.Orden)
            .Select(submenu => new SubmenuItem(submenu.Id, submenu.Nombre, submenu.Ruta, submenu.Pantalla))
            .ToListAsync(cancellationToken);
    }
}
