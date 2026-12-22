namespace API_Back_END.Business.Services;

public sealed record TemporadaResumen(
    int Id,
    string Temporada,
    string Competicion,
    int Grupo,
    int TotalJornadas);

public sealed record ResultadoPartido(
    int Id,
    string Temporada,
    string Competicion,
    int Grupo,
    int TotalJornadas,
    int Jornada,
    DateOnly Fecha,
    string Local,
    string Visitante,
    TimeOnly Hora,
    string Campo,
    string? Resultado);

public sealed record PartidoArrow(
    int Id,
    string Temporada,
    string Competicion,
    int Grupo,
    int Jornada,
    DateOnly Fecha,
    string Local,
    string Visitante,
    TimeOnly Hora,
    string Campo,
    string? Resultado);

public sealed record PartidosArrowResumen(
    PartidoArrow? UltimoPartido,
    PartidoArrow? ProximoPartido);

public sealed record GuardarResultado(
    string Temporada,
    string Competicion,
    int Grupo,
    int TotalJornadas,
    int Jornada,
    DateOnly Fecha,
    string Local,
    string Visitante,
    TimeOnly Hora,
    string Campo,
    string? Resultado);

public sealed record GuardarPartidoResultado(
    string Local,
    string Visitante,
    TimeOnly Hora,
    string Campo,
    string? Resultado);

public sealed record GuardarJornadaResultado(
    int Jornada,
    DateOnly Fecha,
    IReadOnlyList<GuardarPartidoResultado> Partidos);

public sealed record GuardarCompeticionResultados(
    string Temporada,
    string Competicion,
    int Grupo,
    int TotalJornadas,
    IReadOnlyList<GuardarJornadaResultado> Jornadas);

public enum ResultadoOperacionEstado
{
    Correcto,
    DatosInvalidos,
    NoEncontrado
}

public sealed record ResultadoOperacion<T>(
    ResultadoOperacionEstado Estado,
    T? Valor = default,
    string? Mensaje = null);
