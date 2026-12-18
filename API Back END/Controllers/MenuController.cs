using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public record MenuItem(string Id, string Nombre, string Ruta);

public record SubmenuItem(string Id, string Nombre, string Ruta, string Pantalla);

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<MenuItem>> Get()
    {
        // Temporal: menú fijo hasta que venga de BBDD.
        return Ok(new[]
        {
            new MenuItem("inicio", "Inicio", "/inicio"),
            new MenuItem("administracion", "Administración", "/administracion")
        });
    }

    [HttpGet("{menuId}/submenu")]
    public ActionResult<IEnumerable<SubmenuItem>> GetSubmenu(string menuId)
    {
        // Temporal: submenús fijos hasta que vengan de BBDD.
        switch (menuId.ToLowerInvariant())
        {
            case "administracion":
                return Ok(new[] { new SubmenuItem("usuarios", "Usuarios", "/administracion/usuarios", "users") });
            case "inicio":
                return Ok(new[] { new SubmenuItem("usuarios", "Inicio", "", "index") });
            default:
                return NotFound();
        }
    }
}
