namespace API_Back_END.Business.Services;

public sealed record Disco(
    int Id,
    int UsuarioId,
    string UsuarioEmail,
    string Nombre,
    string Tipo,
    string? Marca,
    string? Modelo,
    string? NumeroSerie,
    long? CapacidadGb);

public sealed record GuardarDisco(
    int UsuarioId,
    string Nombre,
    string Tipo,
    string? Marca,
    string? Modelo,
    string? NumeroSerie,
    long? CapacidadGb);
