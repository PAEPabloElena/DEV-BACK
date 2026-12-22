namespace API_Back_END;

public static class Permisos
{
    public const string UsuariosLeer = "usuarios.leer";
    public const string UsuariosCrear = "usuarios.crear";
    public const string UsuariosEditar = "usuarios.editar";
    public const string UsuariosEliminar = "usuarios.eliminar";
    public const string RolesLeer = "roles.leer";
    public const string UsuariosRolesAsignar = "usuarios.roles.asignar";
    public const string DiscosGestionar = "discos.gestionar";
    public const string ResultadosLeer = "resultados.leer";
    public const string ClasificacionLeer = "clasificacion.leer";

    public static readonly string[] Todos =
    {
        UsuariosLeer, UsuariosCrear, UsuariosEditar, UsuariosEliminar, RolesLeer, ResultadosLeer, ClasificacionLeer
    };

}
