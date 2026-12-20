namespace API_Back_END.Infrastructure.Entities;

public class RolPermisoEntity : ControlEdicionEntity
{
    public int RolId { get; set; }
    public RolEntity Rol { get; set; } = null!;
    public int PermisoId { get; set; }
    public PermisoEntity Permiso { get; set; } = null!;
}
