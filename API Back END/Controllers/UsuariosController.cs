using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarios;

    public UsuariosController(UsuarioService usuarios) => _usuarios = usuarios;

    [Authorize(Policy = Permisos.UsuariosLeer)]
    [HttpGet]
    public ActionResult<IEnumerable<Usuario>> Get() => Ok(_usuarios.ObtenerTodos());

    [Authorize(Policy = Permisos.UsuariosCrear)]
    [HttpPost]
    public ActionResult<Usuario> Post([FromBody] Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Email))
            return BadRequest(new { mensaje = "El email es obligatorio" });

        if (_usuarios.Buscar(usuario.Email) is not null)
            return Conflict(new { mensaje = "El usuario ya existe" });

        // Temporal: sin BBDD no se guarda; se devuelve el usuario recibido.
        return Created($"/api/usuarios/{usuario.Email}", usuario);
    }

    [Authorize(Policy = Permisos.UsuariosEditar)]
    [HttpPut("{email}")]
    public ActionResult<Usuario> Put(string email, [FromBody] Usuario usuario)
    {
        if (_usuarios.Buscar(email) is null)
            return NotFound();

        // Temporal: sin BBDD no se guarda; se devuelve el usuario recibido.
        return Ok(usuario with { Email = email });
    }

    [Authorize(Policy = Permisos.UsuariosEliminar)]
    [HttpDelete("{email}")]
    public IActionResult Delete(string email)
    {
        if (_usuarios.Buscar(email) is null)
            return NotFound();

        // Temporal: sin BBDD no se borra nada.
        return NoContent();
    }
}
