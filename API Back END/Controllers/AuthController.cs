using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public record LoginRequest(string? Usuario, string? Password);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly UsuarioService _usuarios;

    public AuthController(TokenService tokenService, UsuarioService usuarios)
    {
        _tokenService = tokenService;
        _usuarios = usuarios;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var encontrado = _usuarios.Buscar(request.Usuario?.Trim() ?? string.Empty);
        if (encontrado is null || encontrado.Estado != UsuarioService.EstadoActivo)
            return Unauthorized(new { mensaje = "Usuario no autorizado" });

        var usuario = encontrado.Email;
        var roles = encontrado.Roles;
        var permisos = Permisos.DeRoles(roles).ToList();
        var (token, caduca) = _tokenService.Generar(usuario, roles);
        return Ok(new { mensaje = "OK", usuario, roles, permisos, token, caduca });
    }

    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        usuario = User.Identity?.Name,
        roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value),
        permisos = User.FindAll(TokenService.ClaimPermiso).Select(c => c.Value)
    });

    [HttpGet("permiso/{permiso}")]
    public IActionResult TienePermiso(string permiso) =>
        Ok(new { permiso, tiene = User.HasClaim(TokenService.ClaimPermiso, permiso) });
}

