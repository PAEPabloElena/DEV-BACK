# Contexto del backend

## Propósito y estructura

Solución ASP.NET Core Web API en `API Back END.slnx`, con el proyecto web (`API Back END/API Back END.csproj`) y la biblioteca `API Back END.Infrastructure/`, ambos en .NET 10. El espacio de nombres raíz de la API es `API_Back_END`; los controladores están en `API Back END/Controllers/`. La aplicación configura servicios y middleware en `Program.cs`.

`API Back END.Infrastructure` contiene el modelo EF Core para SQL Server: `AppDbContext`, entidades para usuarios, roles, permisos, menús y submenús, y sus relaciones. Las siete entidades heredan `FechaInsercion`, `FechaModificacion`, `UsuarioCreacion` y `UsuarioModificacion`; `SaveChanges` asigna esos valores al insertar y modificar, y protege los datos de creación frente a cambios posteriores. `MenuEntity` y `SubmenuEntity` reflejan los datos de `MenuController`; el id de submenu es compuesto con `MenuId`, y la tabla se llama `MenusSub`. `appsettings.Development.json` apunta a `(localdb)\MSSQLLocalDB`, y `Program.cs` registra Infrastructure al existir `ConnectionStrings:SqlServer`. Los servicios de usuarios, autenticación, roles y menús consultan `AppDbContext`. Los scripts `Database/Initialize-ApiBackEnd.sql` y `Database/Actualizar-Control-Edicion.sql` crean/actualizan la base y cargan los valores iniciales. No hay migraciones EF Core.

## Funcionalidad actual

- `AuthController` (`/api/auth`): `POST /login` consulta usuario, roles y permisos en SQL Server, valida el hash de contraseña y emite un JWT; `GET /me` y `GET /permiso/{permiso}` vuelven a consultar datos vigentes en la base.
- `UsuariosController` (`/api/usuarios`): lista, crea, edita y borra con EF Core y políticas de permisos. Las respuestas incluyen el id y las columnas de creación/modificación. La creación pide contraseña y guarda solo el hash.
- `RolesController` (`/api/roles`): lee roles y permisos desde SQL Server.
- `MenuController` (`/api/menu`): lee menús y submenús desde las tablas `Menus` y `MenusSub`.
- `Permisos` conserva los códigos usados por las políticas, mientras que los roles y sus permisos efectivos vienen de la base de datos.
- `WeatherForecast.cs` es un modelo de ejemplo; actualmente no hay un controlador de previsión meteorológica en el código fuente.

## Autenticación y configuración

`Program.cs` requiere usuario autenticado globalmente para los controladores, salvo acciones marcadas `[AllowAnonymous]`, y registra políticas basadas en el claim `permiso`. JWT valida emisor, audiencia, caducidad y firma. En desarrollo se publica OpenAPI y Swagger UI.

La clave JWT se lee de `Jwt:Key`; `TokenService.ObtenerClave` exige al menos 32 caracteres y falla si falta. No se debe guardar la clave en `appsettings*.json`: usar user-secrets o la variable `Jwt__Key`. Emisor, audiencia y duración se configuran con `Jwt:Issuer`, `Jwt:Audience` y `Jwt:ExpiresMinutes`. El proyecto tiene `UserSecretsId` configurado.

## Límites que deben tenerse presentes

- El login valida la contraseña contra `PasswordHash`. Los dos usuarios iniciales tienen `PENDIENTE_GENERAR_HASH`, por lo que no pueden iniciar sesión hasta asignarles un hash válido. Los usuarios nuevos creados por la API requieren contraseña y reciben un hash.
- Los endpoints protegidos requieren un JWT con el permiso correspondiente. Para probar creación, edición o borrado hace falta una cuenta con contraseña configurada y el permiso del token.
- El CRUD de usuarios y las consultas de roles, permisos, menús y submenús usan la base de datos configurada en `ConnectionStrings:SqlServer`.
- El filtro global exige autenticación, pero `MenuController` no declara una política de autorización específica. Revisar si el menú debe requerir un permiso antes de exponerlo a distintos roles.
- `API Back END.http` contiene ejemplos de login y operaciones CRUD de usuarios; las credenciales de los usuarios iniciales requieren un hash válido.
- No se encontró un proyecto de pruebas.

## Comandos habituales

Desde la raíz del repositorio:

```powershell
dotnet restore "API Back END.slnx"
dotnet build "API Back END.slnx"
dotnet run --project "API Back END/API Back END.csproj"
```

No editar `bin/` ni `obj/`; son artefactos generados.
