# Contexto del backend

## Propósito y estructura

Solución ASP.NET Core Web API en `API Back END.slnx`, con tres proyectos .NET 10: API (`API Back END/`), negocio (`API Back END.Business/`) e infraestructura (`API Back END.Infrastructure/`). Las dependencias siguen API → Business → Infrastructure; la API no referencia ni usa Infrastructure directamente. Los controladores están en `API Back END/Controllers/` y la aplicación configura servicios y middleware en `Program.cs`.

`API Back END.Infrastructure` contiene el modelo EF Core de SQL Server: `AppDbContext`, entidades de usuarios, roles, permisos, menús y submenús. Las entidades auditadas guardan fecha y usuario de creación/modificación. `API Back END.Business` implementa los servicios de usuarios, autenticación, roles y menús, y registra Infrastructure mediante `AddBusiness`. `appsettings.Development.json` configura `(localdb)\MSSQLLocalDB` y la base `API_Back_END`. Los scripts `Database/Initialize-ApiBackEnd.sql` y `Database/Actualizar-Control-Edicion.sql` crean/actualizan la base y sus datos iniciales. No hay migraciones EF Core.

## Funcionalidad actual

- `AuthController` (`/api/auth`): `POST /login` consulta usuario, roles y permisos en SQL Server, valida el hash de contraseña y emite un JWT; `GET /me` y `GET /permiso/{permiso}` consultan el estado vigente en la base.
- `UsuariosController` (`/api/usuarios`): lista, crea, edita y borra mediante Business e Infrastructure. La creación requiere contraseña y solo guarda un hash PBKDF2; al editar, la contraseña es opcional.
- `RolesController` (`/api/roles`): lee roles y permisos desde SQL Server.
- `MenuController` (`/api/menu`): lee menús y submenús desde las tablas `Menus` y `MenusSub`.
- `Permisos` conserva los códigos registrados como políticas de autorización; roles y permisos efectivos se obtienen de la base de datos.
- `WeatherForecast.cs` es un modelo de ejemplo; actualmente no hay un controlador de previsión meteorológica en el código fuente.

## Autenticación y configuración

`Program.cs` requiere usuario autenticado globalmente para los controladores, salvo acciones marcadas `[AllowAnonymous]`, y registra políticas basadas en el claim `permiso`. JWT valida emisor, audiencia, caducidad y firma. En desarrollo se publica OpenAPI y Swagger UI.

La clave JWT se lee de `Jwt:Key`; `TokenService.ObtenerClave` exige al menos 32 caracteres y falla si falta. No se debe guardar la clave en `appsettings*.json`: usar user-secrets o la variable `Jwt__Key`. Emisor, audiencia y duración se configuran con `Jwt:Issuer`, `Jwt:Audience` y `Jwt:ExpiresMinutes`. El proyecto tiene `UserSecretsId` configurado.

## Límites que deben tenerse presentes

- El login valida `PasswordHash` con PBKDF2-SHA256. Los dos usuarios iniciales tienen hashes de credenciales temporales de desarrollo; cámbialas antes de usar la API en un entorno real. Los usuarios nuevos creados por la API requieren contraseña y reciben un hash.
- Los endpoints protegidos requieren un JWT con el permiso correspondiente. Para probar creación, edición o borrado hace falta una cuenta con contraseña configurada y el permiso del token.
- El CRUD de usuarios y las consultas de roles, permisos, menús y submenús usan la base de datos configurada en `ConnectionStrings:SqlServer`.
- El filtro global exige autenticación; `MenuController` no declara una política de autorización específica.
- `API Back END.http` contiene ejemplos de login y operaciones CRUD de usuarios.
- No se encontró un proyecto de pruebas.

## Comandos habituales

Desde la raíz del repositorio:

```powershell
dotnet restore "API Back END.slnx"
dotnet build "API Back END.slnx"
dotnet run --project "API Back END/API Back END.csproj"
```

No editar `bin/` ni `obj/`; son artefactos generados.
