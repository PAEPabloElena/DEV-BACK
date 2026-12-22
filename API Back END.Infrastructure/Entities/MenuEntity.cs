namespace API_Back_END.Infrastructure.Entities;

public class MenuEntity : ControlEdicionEntity
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Ruta { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Visible { get; set; } = true;
    public ICollection<SubmenuEntity> Submenus { get; set; } = new List<SubmenuEntity>();
}
