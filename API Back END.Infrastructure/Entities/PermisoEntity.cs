namespace API_Back_END.Infrastructure.Entities;

public class PermisoEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public ICollection<RolPermisoEntity> Roles { get; set; } = new List<RolPermisoEntity>();
}
