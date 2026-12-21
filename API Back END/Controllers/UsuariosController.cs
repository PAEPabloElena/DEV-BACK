using API_Back_END.Business.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed class CrearUsuarioRequest
{
    [Required, EmailAddress, StringLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(150)]
    public string Nombre { get; init; } = string.Empty;

    [Required, MinLength(12), MaxLength(128)]
    public string Password { get; init; } = string.Empty;

    [Required, RegularExpression("^(Activo|Inactivo)$")]
    public string Estado { get; init; } = string.Empty;

    [Required, MinLength(1), MaxLength(20)]
    public List<string> Roles { get; init; } = [];
}

public sealed class ActualizarUsuarioRequest
{
    [Required, StringLength(150)]
    public string Nombre { get; init; } = string.Empty;

    [MaxLength(128)]
    public string? Password { get; init; }

    [Required, RegularExpression("^(Activo|Inactivo)$")]
    public string Estado { get; init; } = string.Empty;

    [Required, MinLength(1), MaxLength(20)]
    public List<string> Roles { get; init; } = [];
}

public sealed class CambiarPasswordRequest
{
    [Required, MinLength(12), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(IUsuarioService usuarios) : ControllerBase
{
    [Authorize(Policy = Permisos.UsuariosLeer)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> Get(CancellationToken cancellationToken) =>
        Ok(await usuarios.ObtenerTodosAsync(cancellationToken));

    [Authorize(Policy = Permisos.UsuariosCrear)]
    [Authorize(Policy = Permisos.UsuariosRolesAsignar)]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CrearUsuarioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await usuarios.CrearAsync(
            new CrearUsuario(request.Email, request.Nombre, request.Password, request.Estado, request.Roles), cancellationToken);
        return resultado.Estado switch
        {
            ResultadoEstado.Correcto => Created($"/api/usuarios/{resultado.Valor!.Email}", resultado.Valor),
            ResultadoEstado.Conflicto => Conflict(new { mensaje = resultado.Mensaje }),
            _ => BadRequest(new { mensaje = resultado.Mensaje })
        };
    }

    [Authorize(Policy = Permisos.UsuariosEditar)]
    [Authorize(Policy = Permisos.UsuariosRolesAsignar)]
    [HttpPut("{email}")]
    public async Task<IActionResult> Put(string email, [FromBody] ActualizarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await usuarios.ActualizarAsync(email,
            new ActualizarUsuario(request.Nombre, request.Password, request.Estado, request.Roles), cancellationToken);
        return resultado.Estado switch
        {
            ResultadoEstado.Correcto => Ok(resultado.Valor),
            ResultadoEstado.NoEncontrado => NotFound(),
            _ => BadRequest(new { mensaje = resultado.Mensaje })
        };
    }

    [Authorize(Policy = Permisos.UsuariosEditar)]
    [HttpPut("{email}/password")]
    public async Task<IActionResult> CambiarPassword(
        string email,
        [FromBody] CambiarPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await usuarios.CambiarPasswordAsync(email, request.Password, cancellationToken);
        return resultado switch
        {
            ResultadoEstado.Correcto => NoContent(),
            ResultadoEstado.NoEncontrado => NotFound(),
            _ => BadRequest(new { mensaje = "La contraseña es obligatoria." })
        };
    }

    [Authorize(Policy = Permisos.UsuariosEliminar)]
    [HttpDelete("{email}")]
    public async Task<IActionResult> Delete(string email, CancellationToken cancellationToken) =>
        await usuarios.EliminarAsync(email, cancellationToken) ? NoContent() : NotFound();
}
