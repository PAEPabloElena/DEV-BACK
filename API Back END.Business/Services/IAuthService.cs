namespace API_Back_END.Business.Services;

public interface IAuthService
{
    Task<SesionUsuario?> AutenticarAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<SesionUsuario?> ObtenerSesionAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> TienePermisoAsync(string email, string permiso, CancellationToken cancellationToken = default);
}
