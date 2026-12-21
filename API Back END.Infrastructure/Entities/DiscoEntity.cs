namespace API_Back_END.Infrastructure.Entities;

public class DiscoEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public long? CapacidadGb { get; set; }
    public UsuarioEntity Usuario { get; set; } = null!;
}
