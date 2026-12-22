using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed record BorrarDatosDeportivosRequest(bool Confirmar);

[ApiController]
[Authorize(Roles = "administrador")]
[Route("api/mantenimiento")]
public sealed class MantenimientoController(IMantenimientoDatosService mantenimiento) : ControllerBase
{
    [HttpPost("borrar-datos-deportivos")]
    public async Task<IActionResult> BorrarDatosDeportivos(
        [FromBody] BorrarDatosDeportivosRequest request,
        CancellationToken cancellationToken)
    {
        if (!request.Confirmar)
            return BadRequest(new { mensaje = "Envía confirmar=true para autorizar el borrado físico." });

        var prefijoBackup = await mantenimiento.BorrarDatosDeportivosAsync(cancellationToken);
        return Ok(new
        {
            mensaje = "Datos borrados físicamente; las copias de respaldo se conservaron en la base de datos.",
            prefijoBackup,
            tablasBackup = new[]
            {
                $"{prefijoBackup}_Temporadas",
                $"{prefijoBackup}_Jornadas",
                $"{prefijoBackup}_Partidos",
                $"{prefijoBackup}_Resultados",
                $"{prefijoBackup}_Clasificacion"
            }
        });
    }
}
