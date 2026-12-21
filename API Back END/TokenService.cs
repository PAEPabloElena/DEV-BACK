using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace API_Back_END;

public class TokenService
{
    public const string ClaimPermiso = "permiso";

    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public static SymmetricSecurityKey ObtenerClave(IConfiguration config)
    {
        var key = config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Falta Jwt:Key (mínimo 32 caracteres). Configúrala con user-secrets o variable de entorno.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }

    public (string Token, DateTime Caduca) Generar(string usuario, IEnumerable<string> roles, IEnumerable<string> permisos)
    {
        var caduca = DateTime.UtcNow.AddMinutes(_config.GetValue("Jwt:ExpiresMinutes", 15));
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, usuario),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(permisos.Select(p => new Claim(ClaimPermiso, p)));

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: caduca,
            signingCredentials: new SigningCredentials(ObtenerClave(_config), SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), caduca);
    }
}
