using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController(IRolesService roles) : ControllerBase
{
    [Authorize(Policy = Permisos.RolesLeer)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rol>>> Get(CancellationToken cancellationToken) =>
        Ok(await roles.ObtenerTodosAsync(cancellationToken));
}
