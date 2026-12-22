namespace API_Back_END.Business.Services;

public interface IResultadoService
{
    Task<IReadOnlyList<TemporadaResumen>> ObtenerTemporadasAsync(
        CancellationToken cancellationToken = default);
    Task<PartidosArrowResumen> ObtenerPartidosArrowAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResultadoPartido>> ObtenerTodosAsync(
        string? temporada,
        string? competicion,
        int? grupo,
        int? jornada,
        CancellationToken cancellationToken = default);

    Task<ResultadoPartido?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GuardarCompeticionResultados?> ObtenerCompeticionAsync(
        string temporada,
        string competicion,
        int grupo,
        CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<int>> ImportarAsync(
        GuardarCompeticionResultados solicitud,
        CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<ResultadoPartido>> CrearAsync(
        GuardarResultado solicitud,
        CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<ResultadoPartido>> ActualizarAsync(
        int id,
        GuardarResultado solicitud,
        CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
