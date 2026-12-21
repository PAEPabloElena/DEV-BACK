using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController(IMenuService menuService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuItem>>> Get(CancellationToken cancellationToken) =>
        Ok(await menuService.ObtenerTodosAsync(cancellationToken));

    [HttpGet("{menuId}/submenu")]
    public async Task<ActionResult<IEnumerable<SubmenuItem>>> GetSubmenu(string menuId, CancellationToken cancellationToken)
    {
        var submenus = await menuService.ObtenerSubmenusAsync(menuId, cancellationToken);
        return submenus is null ? NotFound() : Ok(submenus);
    }
}
