namespace API_Back_END;

public record Rol(string Nombre, List<string> Permisos);

public static class Permisos
{
    public const string UsuariosLeer = "usuarios.leer";
    public const string UsuariosCrear = "usuarios.crear";
    public const string UsuariosEditar = "usuarios.editar";
    public const string UsuariosEliminar = "usuarios.eliminar";
    public const string RolesLeer = "roles.leer";

    public static readonly string[] Todos =
    {
        UsuariosLeer, UsuariosCrear, UsuariosEditar, UsuariosEliminar, RolesLeer
    };

    private static readonly Dictionary<string, string[]> PorRol = new(StringComparer.OrdinalIgnoreCase)
    {
        ["administrador"] = Todos,
        ["lectura"] = new[] { UsuariosLeer, RolesLeer }
    };

    public static IEnumerable<Rol> ObtenerRoles() =>
        PorRol.Select(r => new Rol(r.Key, r.Value.ToList()));

    public static IEnumerable<string> DeRoles(IEnumerable<string> roles) =>
        roles.SelectMany(r => PorRol.TryGetValue(r, out var p) ? p : Array.Empty<string>()).Distinct();
}
