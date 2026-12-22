namespace API_Back_END.Infrastructure.Entities;

public sealed class PartidoEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public int JornadaId { get; set; }
    public string Local { get; set; } = string.Empty;
    public string Visitante { get; set; } = string.Empty;
    public TimeSpan Hora { get; set; }
    public string Campo { get; set; } = string.Empty;
    public string? Resultado { get; set; }
    public JornadaEntity Jornada { get; set; } = null!;
}
