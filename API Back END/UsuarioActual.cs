using System.Security.Claims;
using API_Back_END.Infrastructure.Data;

namespace API_Back_END;

public sealed class UsuarioActual(IHttpContextAccessor httpContextAccessor) : IUsuarioActual
{
    public string Nombre =>
        httpContextAccessor.HttpContext?.User.Identity?.Name
        ?? httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value
        ?? "sistema";
}
