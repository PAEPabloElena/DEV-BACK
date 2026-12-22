namespace API_Back_END.Infrastructure.Entities;

public sealed class JornadaEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public int TemporadaId { get; set; }
    public int Numero { get; set; }
    public DateTime Fecha { get; set; }
    public TemporadaEntity Temporada { get; set; } = null!;
    public ICollection<PartidoEntity> Partidos { get; set; } = new List<PartidoEntity>();
}
