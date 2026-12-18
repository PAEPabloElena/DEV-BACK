using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    [Authorize(Policy = Permisos.RolesLeer)]
    [HttpGet]
    public ActionResult<IEnumerable<Rol>> Get() => Ok(Permisos.ObtenerRoles());
}
