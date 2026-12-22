namespace API_Back_END.Infrastructure.Entities;

public class SubmenuEntity : ControlEdicionEntity
{
    public string MenuId { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Ruta { get; set; } = string.Empty;
    public string Pantalla { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Visible { get; set; } = true;
    public MenuEntity Menu { get; set; } = null!;
}
