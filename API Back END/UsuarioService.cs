namespace API_Back_END;

public record Usuario(string Email, string Nombre, string Estado, List<string> Roles);

public class UsuarioService
{
    public const string EstadoActivo = "Activo";

    // Temporal: usuarios fijos hasta que haya BBDD.
    private static readonly List<Usuario> Usuarios = new()
    {
        new Usuario("paxblete@gmail.com", "Pablo Elena", EstadoActivo, new List<string> { "administrador" }),
        new Usuario("paxblete@hotmail.com", "Juan Ramón", EstadoActivo, new List<string> { "lectura" })
    };

    public IReadOnlyList<Usuario> ObtenerTodos() => Usuarios;

    public Usuario? Buscar(string email) =>
        Usuarios.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}
