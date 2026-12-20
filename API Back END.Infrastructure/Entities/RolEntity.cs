namespace API_Back_END.Infrastructure.Entities;

public class RolEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<UsuarioRolEntity> Usuarios { get; set; } = new List<UsuarioRolEntity>();
    public ICollection<RolPermisoEntity> Permisos { get; set; } = new List<RolPermisoEntity>();
}
