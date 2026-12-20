namespace API_Back_END.Infrastructure.Entities;

public class UsuarioRolEntity : ControlEdicionEntity
{
    public int UsuarioId { get; set; }
    public UsuarioEntity Usuario { get; set; } = null!;
    public int RolId { get; set; }
    public RolEntity Rol { get; set; } = null!;
}
