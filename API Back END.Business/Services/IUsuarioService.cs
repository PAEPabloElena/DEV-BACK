namespace API_Back_END.Business.Services;

public interface IUsuarioService
{
    Task<IReadOnlyList<Usuario>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<Usuario?> BuscarAsync(string email, CancellationToken cancellationToken = default);
    Task<Resultado<Usuario>> CrearAsync(CrearUsuario solicitud, CancellationToken cancellationToken = default);
    Task<Resultado<Usuario>> ActualizarAsync(string email, ActualizarUsuario solicitud, CancellationToken cancellationToken = default);
    Task<ResultadoEstado> CambiarPasswordAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(string email, CancellationToken cancellationToken = default);
}
