using System.Security.Claims;
using API_Back_END.Infrastructure.Data;
using Microsoft.AspNetCore.Http;

namespace API_Back_END.Business.Services;

internal sealed class UsuarioActual(IHttpContextAccessor httpContextAccessor) : IUsuarioActual
{
    public string Nombre => httpContextAccessor.HttpContext?.User.Identity?.Name
        ?? httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value
        ?? "sistema";
}
