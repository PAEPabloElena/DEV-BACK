using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed record CrearUsuarioRequest(string Email, string Nombre, string Password, string Estado, List<string> Roles);
public sealed record ActualizarUsuarioRequest(string Nombre, string? Password, string Estado, List<string> Roles);
public sealed record CambiarPasswordRequest(string Password);

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(IUsuarioService usuarios) : ControllerBase
{
    [Authorize(Policy = Permisos.UsuariosLeer)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> Get(CancellationToken cancellationToken) =>
        Ok(await usuarios.ObtenerTodosAsync(cancellationToken));

    [Authorize(Policy = Permisos.UsuariosCrear)]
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
