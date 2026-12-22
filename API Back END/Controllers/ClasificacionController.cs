using System.Text.Json;
using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

[ApiController]
[Authorize(Policy = Permisos.ClasificacionLeer)]
[Route("api/[controller]")]
public sealed class ClasificacionController(IClasificacionService clasificacion) : ControllerBase
{
    [HttpGet("metadatos")]
    public async Task<ActionResult<IEnumerable<ClasificacionMetadato>>> GetMetadatos(
        CancellationToken cancellationToken) =>
        Ok(await clasificacion.ObtenerMetadatosAsync(cancellationToken));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClasificacionRegistro>>> Get(
        [FromQuery] string? codigoCompeticion,
        [FromQuery] string? codigoGrupo,
        [FromQuery] int? jornada,
        CancellationToken cancellationToken) =>
        Ok(await clasificacion.ObtenerTodasAsync(codigoCompeticion, codigoGrupo, jornada, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClasificacionRegistro>> GetById(int id, CancellationToken cancellationToken)
    {
        var registro = await clasificacion.ObtenerPorIdAsync(id, cancellationToken);
        return registro is null ? NotFound() : Ok(registro);
    }

    [Authorize(Roles = "administrador")]
    [HttpPost]
    [HttpPost("importar")]
    public async Task<IActionResult> Post([FromBody] JsonElement datos, CancellationToken cancellationToken)
    {
        var operacion = await clasificacion.ImportarAsync(datos.GetRawText(), cancellationToken);
        return operacion.Estado == ResultadoOperacionEstado.Correcto
            ? Ok(new { clasificacion = operacion.Valor })
            : BadRequest(new { mensaje = operacion.Mensaje });
    }

    [Authorize(Roles = "administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] JsonElement datos, CancellationToken cancellationToken)
    {
        var operacion = await clasificacion.ActualizarAsync(id, datos.GetRawText(), cancellationToken);
        return operacion.Estado switch
        {
            ResultadoOperacionEstado.Correcto => Ok(operacion.Valor),
            ResultadoOperacionEstado.NoEncontrado => NotFound(),
            _ => BadRequest(new { mensaje = operacion.Mensaje })
        };
    }

    [Authorize(Roles = "administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await clasificacion.EliminarAsync(id, cancellationToken) ? NoContent() : NotFound();
}
