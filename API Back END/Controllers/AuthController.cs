using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API_Back_END.Business.Services;

namespace API_Back_END.Controllers;

public record LoginRequest(string? Usuario, string? Password);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IAuthService _authService;

    public AuthController(TokenService tokenService, IAuthService authService)
    {
        _tokenService = tokenService;
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Usuario) || string.IsNullOrWhiteSpace(request.Password))
            return Unauthorized(new { mensaje = "Usuario no autorizado" });

        var sesion = await _authService.AutenticarAsync(request.Usuario.Trim(), request.Password, cancellationToken);
        if (sesion is null)
            return Unauthorized(new { mensaje = "Usuario no autorizado" });
        var (token, caduca) = _tokenService.Generar(sesion.Email, sesion.Roles, sesion.Permisos);
        var usuario = sesion.Email;
        var roles = sesion.Roles;
        var permisos = sesion.Permisos;
        return Ok(new { mensaje = "OK", usuario, roles, permisos, token, caduca });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var email = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized();
        var sesion = await _authService.ObtenerSesionAsync(email, cancellationToken);
        return sesion is null
            ? NotFound()
            : Ok(new { usuario = sesion.Email, nombre = sesion.Nombre, roles = sesion.Roles, permisos = sesion.Permisos });
    }

    [HttpGet("permiso/{permiso}")]
    public async Task<IActionResult> TienePermiso(string permiso, CancellationToken cancellationToken)
    {
        var email = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized();
        var tiene = await _authService.TienePermisoAsync(email, permiso, cancellationToken);
        return Ok(new { permiso, tiene });
    }
}

