namespace API_Back_END.Business.Services;

public sealed record Usuario(int Id, string Email, string Nombre, string Estado, List<string> Roles);
public sealed record CrearUsuario(string Email, string Nombre, string Password, string Estado, List<string> Roles);
public sealed record ActualizarUsuario(string Nombre, string? Password, string Estado, List<string> Roles);
public sealed record Rol(int Id, string Nombre, List<string> Permisos);
public sealed record MenuItem(string Id, string Nombre, string Ruta, bool Visible);
public sealed record SubmenuItem(string Id, string Nombre, string Ruta, string Pantalla, bool Visible);
public sealed record SesionUsuario(string Email, string Nombre, List<string> Roles, List<string> Permisos);

public enum ResultadoEstado { Correcto, NoEncontrado, Conflicto, DatosInvalidos, NoAutorizado }
public sealed record Resultado<T>(ResultadoEstado Estado, T? Valor = default, string? Mensaje = null);
