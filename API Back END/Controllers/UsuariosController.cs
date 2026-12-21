using API_Back_END.Business.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed record CrearUsuarioRequest(
    [property: Required, EmailAddress, StringLength(320)] string Email,
    [property: Required, StringLength(150)] string Nombre,
    [property: Required, MinLength(12), MaxLength(128)] string Password,
    [property: Required, RegularExpression("^(Activo|Inactivo)$")] string Estado,
    [property: Required, MinLength(1), MaxLength(20)] List<string> Roles);

public sealed record ActualizarUsuarioRequest(
    [property: Required, StringLength(150)] string Nombre,
    [property: MaxLength(128)] string? Password,
    [property: Required, RegularExpression("^(Activo|Inactivo)$")] string Estado,
    [property: Required, MinLength(1), MaxLength(20)] List<string> Roles);

public sealed record CambiarPasswordRequest([property: Required, MinLength(12), MaxLength(128)] string Password);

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
