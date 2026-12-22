namespace API_Back_END.Business.Services;

public interface IClasificacionService
{
    Task<IReadOnlyList<ClasificacionMetadato>> ObtenerMetadatosAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClasificacionRegistro>> ObtenerTodasAsync(
        string? codigoCompeticion,
        string? codigoGrupo,
        int? jornada,
        CancellationToken cancellationToken = default);

    Task<ClasificacionRegistro?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<IReadOnlyList<ClasificacionRegistro>>> ImportarAsync(string datosJson, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<IReadOnlyList<ClasificacionRegistro>>> ActualizarAsync(int id, string datosJson, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
