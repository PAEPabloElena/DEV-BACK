namespace API_Back_END.Infrastructure.Entities;

public sealed class ResultadoEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Temporada { get; set; } = string.Empty;
    public string Competicion { get; set; } = string.Empty;
    public int Grupo { get; set; }
    public int TotalJornadas { get; set; }
    public int Jornada { get; set; }
    public DateTime Fecha { get; set; }
    public string Local { get; set; } = string.Empty;
    public string Visitante { get; set; } = string.Empty;
    public TimeSpan Hora { get; set; }
    public string Campo { get; set; } = string.Empty;
    public string? Resultado { get; set; }
}
