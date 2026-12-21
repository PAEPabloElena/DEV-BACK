namespace API_Back_END.Infrastructure.Entities;

public class UsuarioEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = "Activo";
    public string PasswordHash { get; set; } = string.Empty;
    public ICollection<UsuarioRolEntity> Roles { get; set; } = new List<UsuarioRolEntity>();
    public ICollection<DiscoEntity> Discos { get; set; } = new List<DiscoEntity>();
}
