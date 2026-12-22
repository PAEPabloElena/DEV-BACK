namespace API_Back_END.Infrastructure.Entities;

public sealed class TemporadaEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Temporada { get; set; } = string.Empty;
    public string Competicion { get; set; } = string.Empty;
    public int Grupo { get; set; }
    public int TotalJornadas { get; set; }
    public ICollection<JornadaEntity> Jornadas { get; set; } = new List<JornadaEntity>();
}
