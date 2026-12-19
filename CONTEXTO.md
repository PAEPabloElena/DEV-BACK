# Contexto del backend

## Propósito y estructura

Solución ASP.NET Core Web API en `API Back END.slnx`, con el proyecto web (`API Back END/API Back END.csproj`) y la biblioteca `API Back END.Infrastructure/`, ambos en .NET 10. El espacio de nombres raíz de la API es `API_Back_END`; los controladores están en `API Back END/Controllers/`. La aplicación configura servicios y middleware en `Program.cs`.

`API Back END.Infrastructure` contiene el modelo EF Core inicial para SQL Server: `AppDbContext`, entidades de usuarios, roles, permisos y sus relaciones, además del método `AddInfrastructure` para registrar el contexto cuando haya una cadena `ConnectionStrings:SqlServer`. La API referencia este proyecto, pero aún no llama a `AddInfrastructure`; no existe cadena de conexión, migración ni base de datos configurada. El modelo es una base inicial y deberá ajustarse a los requisitos reales.

## Funcionalidad actual

- `AuthController` (`/api/auth`): `POST /login` emite un JWT y `GET /me` y `GET /permiso/{permiso}` consultan sus claims.
- `UsuariosController` (`/api/usuarios`): lista, creación, edición y borrado con políticas de permisos.
- `RolesController` (`/api/roles`): lista roles y permisos.
- `MenuController` (`/api/menu`): entrega un menú y submenús fijos.
- `UsuarioService` contiene dos usuarios de ejemplo en memoria; `Permisos` define permisos y su asignación a roles (`administrador`, `lectura`). No hay base de datos ni persistencia: las operaciones de escritura de usuarios solo devuelven respuestas y no guardan cambios.
- `WeatherForecast.cs` es un modelo de ejemplo; actualmente no hay un controlador de previsión meteorológica en el código fuente.

## Autenticación y configuración

`Program.cs` requiere usuario autenticado globalmente para los controladores, salvo acciones marcadas `[AllowAnonymous]`, y registra políticas basadas en el claim `permiso`. JWT valida emisor, audiencia, caducidad y firma. En desarrollo se publica OpenAPI y Swagger UI.

La clave JWT se lee de `Jwt:Key`; `TokenService.ObtenerClave` exige al menos 32 caracteres y falla si falta. No se debe guardar la clave en `appsettings*.json`: usar user-secrets o la variable `Jwt__Key`. Emisor, audiencia y duración se configuran con `Jwt:Issuer`, `Jwt:Audience` y `Jwt:ExpiresMinutes`. El proyecto tiene `UserSecretsId` configurado.

## Límites que deben tenerse presentes

- El login busca el usuario por el campo `Usuario` de la petición (se compara con su email), pero **no valida `Password`**. Los usuarios de ejemplo pueden obtener un token con solo conocer el email; no considerar esta autenticación apta para producción.
- Los usuarios, roles y menús son datos fijos en memoria; no hay almacenamiento, registro de usuarios ni gestión persistente.
- El filtro global exige autenticación, pero `MenuController` no declara una política de autorización específica. Revisar si el menú debe requerir un permiso antes de exponerlo a distintos roles.
- `API Back END.http` contiene ejemplos que pueden no corresponder con el comportamiento actual (por ejemplo, `/weatherforecast` no tiene controlador y el login de ejemplo usa credenciales ficticias).
- No se encontró un proyecto de pruebas.

## Comandos habituales

Desde la raíz del repositorio:

```powershell
dotnet restore "API Back END.slnx"
dotnet build "API Back END.slnx"
dotnet run --project "API Back END/API Back END.csproj"
```

No editar `bin/` ni `obj/`; son artefactos generados.
