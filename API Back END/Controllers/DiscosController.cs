using System.ComponentModel.DataAnnotations;
using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed class GuardarDiscoRequest
{
    [Range(1, int.MaxValue)]
    public int UsuarioId { get; init; }

    [Required, StringLength(150)]
    public string Nombre { get; init; } = string.Empty;

    [Required, StringLength(60)]
    public string Tipo { get; init; } = string.Empty;

    [StringLength(100)]
    public string? Marca { get; init; }

    [StringLength(100)]
    public string? Modelo { get; init; }

    [StringLength(100)]
    public string? NumeroSerie { get; init; }

    [Range(1, long.MaxValue)]
    public long? CapacidadGb { get; init; }
}

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DiscosController(IDiscoService discos) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Disco>>> Get(
        [FromQuery] int? usuarioId,
        CancellationToken cancellationToken)
    {
        var esAdministrador = User.IsInRole("administrador");
        return Ok(await discos.ObtenerTodosAsync(esAdministrador, usuarioId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Disco>> GetById(int id, CancellationToken cancellationToken)
    {
        var disco = await discos.ObtenerPorIdAsync(id, User.IsInRole("administrador"), cancellationToken);
        return disco is null ? NotFound() : Ok(disco);
    }

    [Authorize(Policy = Permisos.DiscosGestionar)]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] GuardarDiscoRequest request, CancellationToken cancellationToken)
    {
        var resultado = await discos.CrearAsync(Convertir(request), cancellationToken);
        return resultado.Estado == ResultadoEstado.Correcto
            ? CreatedAtAction(nameof(GetById), new { id = resultado.Valor!.Id }, resultado.Valor)
            : BadRequest(new { mensaje = resultado.Mensaje });
    }

    [Authorize(Policy = Permisos.DiscosGestionar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        [FromBody] GuardarDiscoRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await discos.ActualizarAsync(id, Convertir(request), cancellationToken);
        return resultado.Estado switch
        {
            ResultadoEstado.Correcto => Ok(resultado.Valor),
            ResultadoEstado.NoEncontrado => NotFound(),
            _ => BadRequest(new { mensaje = resultado.Mensaje })
        };
    }

    [Authorize(Policy = Permisos.DiscosGestionar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await discos.EliminarAsync(id, cancellationToken) ? NoContent() : NotFound();

    private static GuardarDisco Convertir(GuardarDiscoRequest request) =>
        new(request.UsuarioId, request.Nombre, request.Tipo, request.Marca, request.Modelo,
            request.NumeroSerie, request.CapacidadGb);
}
