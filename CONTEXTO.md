# Contexto del backend

## Propósito y estructura

Solución ASP.NET Core Web API en `API Back END.slnx`, con tres proyectos .NET 10: API (`API Back END/`), negocio (`API Back END.Business/`) e infraestructura (`API Back END.Infrastructure/`). Las dependencias siguen API → Business → Infrastructure; la API no referencia ni usa Infrastructure directamente. Los controladores están en `API Back END/Controllers/` y la aplicación configura servicios y middleware en `Program.cs`.

`API Back END.Infrastructure` contiene el modelo EF Core de SQL Server: `AppDbContext`, entidades de usuarios, roles, permisos, menús, submenús y discos. Las entidades auditadas guardan fecha y usuario de creación/modificación. `API Back END.Business` implementa los servicios y registra Infrastructure mediante `AddBusiness`. `appsettings.Development.json` configura `(localdb)\MSSQLLocalDB` y la base `API_Back_END`. Los scripts de `Database/` inicializan la base o añaden cambios idempotentes, incluida `Actualizar-Discos.sql`. No hay migraciones EF Core.

## Funcionalidad actual

- `AuthController` (`/api/auth`): `POST /login` consulta usuario, roles y permisos en SQL Server, valida el hash de contraseña y emite un JWT; `GET /me` y `GET /permiso/{permiso}` consultan el estado vigente en la base.
- `UsuariosController` (`/api/usuarios`): lista, crea, edita, cambia contraseña y borra mediante Business e Infrastructure. Los DTOs validan los datos; solo el rol `administrador` puede asignar roles.
- `RolesController` (`/api/roles`): lee roles y permisos desde SQL Server.
- `MenuController` (`/api/menu`): lee menús y submenús desde las tablas `Menus` y `MenusSub`.
- El menú superior `Stock` expone el submenú `Discos` para la ruta `/stock/discos`.
- `DiscosController` (`/api/discos`): CRUD de discos relacionados con usuarios. Los usuarios autenticados consultan sus propios discos; los administradores consultan todos. Solo administradores pueden crear, editar o borrar.
- `ResultadosController` (`/api/resultados`): CRUD de partidos por competición, temporada, grupo y jornada. El permiso `resultados.leer` permite consultar; solo el rol `administrador` puede crear, importar, editar o borrar. `POST /api/resultados/importar` admite el JSON anidado de jornadas y partidos.
- `ClasificacionController` (`/api/clasificacion`): CRUD de instantáneas de clasificación JSON, filtrables por competición, grupo y jornada. El permiso `clasificacion.leer` permite consultar; solo `administrador` puede importar, editar o borrar. Al importar una instantánea con la misma competición, grupo y jornada se actualiza la existente.
- `Permisos` conserva los códigos registrados como políticas de autorización; roles y permisos efectivos se obtienen de la base de datos.
- `WeatherForecast.cs` es un modelo de ejemplo; actualmente no hay un controlador de previsión meteorológica en el código fuente.

## Autenticación y configuración

`Program.cs` requiere autenticación globalmente, salvo acciones marcadas `[AllowAnonymous]`, y registra políticas basadas en permisos y roles. JWT valida emisor, audiencia, firma, algoritmo y expiración; su duración máxima es 15 minutos. HTTPS se redirige y HSTS se activa fuera de desarrollo. CORS solo permite los orígenes configurados en `Cors:AllowedOrigins`; en desarrollo se permiten los orígenes Angular locales en el puerto 4200. El login limita solicitudes por IP y bloquea temporalmente cuentas tras cinco fallos en 15 minutos. En desarrollo se publica OpenAPI y Swagger UI.

La clave JWT se lee de `Jwt:Key`; `TokenService.ObtenerClave` exige al menos 32 caracteres y falla si falta. No se debe guardar la clave en `appsettings*.json`: usar user-secrets o la variable `Jwt__Key`. Emisor, audiencia y duración se configuran con `Jwt:Issuer`, `Jwt:Audience` y `Jwt:ExpiresMinutes`. El proyecto tiene `UserSecretsId` configurado.

## Límites que deben tenerse presentes

- Las contraseñas nuevas usan `PasswordHasher<TUser>` de ASP.NET Core. Los hashes PBKDF2-SHA256 existentes se aceptan durante la transición y se migran al formato de `PasswordHasher` cuando el usuario inicia sesión correctamente. Las contraseñas iniciales son temporales de desarrollo; cámbialas antes de usar la API en un entorno real.
- Los endpoints protegidos requieren un JWT con el permiso correspondiente. Para probar creación, edición o borrado hace falta una cuenta con contraseña configurada y el permiso del token.
- El CRUD de usuarios y las consultas de roles, permisos, menús y submenús usan la base de datos configurada en `ConnectionStrings:SqlServer`.
- El filtro global exige autenticación; `MenuController` no declara una política de autorización específica.
- No hay refresh tokens. Los clientes deben volver a iniciar sesión al expirar el token; un token emitido sigue siendo válido como máximo 15 minutos aunque se cambien permisos en la base.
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
