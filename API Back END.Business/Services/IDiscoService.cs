namespace API_Back_END.Business.Services;

public interface IDiscoService
{
    Task<IReadOnlyList<Disco>> ObtenerTodosAsync(bool esAdministrador, int? usuarioId = null, CancellationToken cancellationToken = default);
    Task<Disco?> ObtenerPorIdAsync(int id, bool esAdministrador, CancellationToken cancellationToken = default);
    Task<Resultado<Disco>> CrearAsync(GuardarDisco solicitud, CancellationToken cancellationToken = default);
    Task<Resultado<Disco>> ActualizarAsync(int id, GuardarDisco solicitud, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
