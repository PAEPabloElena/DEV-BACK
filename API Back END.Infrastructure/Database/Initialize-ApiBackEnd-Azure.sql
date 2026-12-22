/* Script para ejecutar conectado a la base de datos Azure SQL destino. No crea ni cambia de base.
   Idempotente: crea tablas ausentes e inserta solo datos iniciales que falten.
   Las cuentas incluidas usan contraseñas temporales de desarrollo; cámbialas antes de uso real.
*/

SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
        Email nvarchar(320) NOT NULL,
        Nombre nvarchar(150) NOT NULL,
        Estado nvarchar(30) NOT NULL,
        PasswordHash nvarchar(500) NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Usuarios_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Usuarios_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Usuarios_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Usuarios_UsuarioModificacion DEFAULT SUSER_SNAME()
    );
    CREATE UNIQUE INDEX IX_Usuarios_Email ON dbo.Usuarios (Email);
END;
GO

IF OBJECT_ID(N'dbo.Discos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Discos
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Discos PRIMARY KEY,
        UsuarioId int NOT NULL,
        Nombre nvarchar(150) NOT NULL,
        Tipo nvarchar(60) NOT NULL,
        Marca nvarchar(100) NULL,
        Modelo nvarchar(100) NULL,
        NumeroSerie nvarchar(100) NULL,
        CapacidadGb bigint NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Discos_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Discos_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Discos_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Discos_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT FK_Discos_Usuarios_UsuarioId FOREIGN KEY (UsuarioId)
            REFERENCES dbo.Usuarios (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_Discos_UsuarioId ON dbo.Discos (UsuarioId);
END;
GO

IF OBJECT_ID(N'dbo.Resultados', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Resultados
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Resultados PRIMARY KEY,
        Temporada nvarchar(20) NOT NULL,
        Competicion nvarchar(200) NOT NULL,
        Grupo int NOT NULL,
        TotalJornadas int NOT NULL,
        Jornada int NOT NULL,
        Fecha date NOT NULL,
        Local nvarchar(200) NOT NULL,
        Visitante nvarchar(200) NOT NULL,
        Hora time(0) NOT NULL,
        Campo nvarchar(250) NOT NULL,
        Resultado nvarchar(20) NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Resultados_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Resultados_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Resultados_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Resultados_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_Resultados_Grupo CHECK (Grupo > 0),
        CONSTRAINT CK_Resultados_Jornadas CHECK (TotalJornadas > 0 AND Jornada > 0 AND Jornada <= TotalJornadas)
    );
    CREATE INDEX IX_Resultados_Competicion
        ON dbo.Resultados (Temporada, Competicion, Grupo, Jornada);
END;
GO

IF OBJECT_ID(N'dbo.Clasificacion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clasificacion
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clasificacion PRIMARY KEY,
        Estado nvarchar(20) NOT NULL,
        SesionOk nvarchar(20) NOT NULL,
        CodigoCompeticion nvarchar(50) NOT NULL,
        CodigoGrupo nvarchar(50) NOT NULL,
        Jornada int NOT NULL,
        Competicion nvarchar(200) NOT NULL,
        Grupo nvarchar(250) NOT NULL,
        TipoCompeticion nvarchar(20) NOT NULL,
        FechaJornada date NOT NULL,
        CodeEquipo nvarchar(50) NOT NULL,
        Posicion int NOT NULL,
        Nombre nvarchar(200) NOT NULL,
        UrlImagen nvarchar(500) NOT NULL DEFAULT N'',
        Color nvarchar(20) NOT NULL DEFAULT N'',
        Jugados int NOT NULL DEFAULT 0,
        Ganados int NOT NULL DEFAULT 0,
        Perdidos int NOT NULL DEFAULT 0,
        Empatados int NOT NULL DEFAULT 0,
        Penaltis int NOT NULL DEFAULT 0,
        GolesFavor int NOT NULL DEFAULT 0,
        GolesContra int NOT NULL DEFAULT 0,
        JugadosCasa int NOT NULL DEFAULT 0,
        GanadosCasa int NOT NULL DEFAULT 0,
        EmpatadosCasa int NOT NULL DEFAULT 0,
        GanadosPenaltiCasa int NOT NULL DEFAULT 0,
        PerdidosCasa int NOT NULL DEFAULT 0,
        JugadosFuera int NOT NULL DEFAULT 0,
        GanadosFuera int NOT NULL DEFAULT 0,
        EmpatadosFuera int NOT NULL DEFAULT 0,
        GanadosPenaltiFuera int NOT NULL DEFAULT 0,
        PerdidosFuera int NOT NULL DEFAULT 0,
        Puntos int NOT NULL DEFAULT 0,
        PuntosSancion int NOT NULL DEFAULT 0,
        PuntosLocal int NOT NULL DEFAULT 0,
        PuntosVisitante int NOT NULL DEFAULT 0,
        MostrarCoeficiente int NOT NULL DEFAULT 0,
        Coeficiente nvarchar(100) NOT NULL DEFAULT N'',
        RachaJson nvarchar(max) NOT NULL DEFAULT N'[]',
        Host nvarchar(500) NOT NULL DEFAULT N'',
        PromocionesJson nvarchar(max) NOT NULL DEFAULT N'[]',
        DatosJson nvarchar(max) NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Clasificacion_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Clasificacion_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Clasificacion_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Clasificacion_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_Clasificacion_Jornada CHECK (Jornada > 0),
        CONSTRAINT CK_Clasificacion_DatosJson CHECK (ISJSON(DatosJson) = 1)
    );
    CREATE UNIQUE INDEX IX_Clasificacion_Equipo
        ON dbo.Clasificacion (CodigoCompeticion, CodigoGrupo, Jornada, CodeEquipo);
END;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        Nombre nvarchar(80) NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Roles_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Roles_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Roles_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Roles_UsuarioModificacion DEFAULT SUSER_SNAME()
    );
    CREATE UNIQUE INDEX IX_Roles_Nombre ON dbo.Roles (Nombre);
END;
GO

IF OBJECT_ID(N'dbo.Permisos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permisos
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Permisos PRIMARY KEY,
        Codigo nvarchar(100) NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Permisos_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Permisos_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Permisos_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Permisos_UsuarioModificacion DEFAULT SUSER_SNAME()
    );
    CREATE UNIQUE INDEX IX_Permisos_Codigo ON dbo.Permisos (Codigo);
END;
GO

IF OBJECT_ID(N'dbo.UsuariosRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UsuariosRoles
    (
        UsuarioId int NOT NULL,
        RolId int NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_UsuariosRoles_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_UsuariosRoles_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_UsuariosRoles_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_UsuariosRoles_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT PK_UsuariosRoles PRIMARY KEY (UsuarioId, RolId),
        CONSTRAINT FK_UsuariosRoles_Usuarios_UsuarioId FOREIGN KEY (UsuarioId)
            REFERENCES dbo.Usuarios (Id) ON DELETE CASCADE,
        CONSTRAINT FK_UsuariosRoles_Roles_RolId FOREIGN KEY (RolId)
            REFERENCES dbo.Roles (Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.RolesPermisos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RolesPermisos
    (
        RolId int NOT NULL,
        PermisoId int NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_RolesPermisos_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_RolesPermisos_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_RolesPermisos_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_RolesPermisos_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT PK_RolesPermisos PRIMARY KEY (RolId, PermisoId),
        CONSTRAINT FK_RolesPermisos_Roles_RolId FOREIGN KEY (RolId)
            REFERENCES dbo.Roles (Id) ON DELETE CASCADE,
        CONSTRAINT FK_RolesPermisos_Permisos_PermisoId FOREIGN KEY (PermisoId)
            REFERENCES dbo.Permisos (Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.Menus', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Menus
    (
        Id nvarchar(80) NOT NULL CONSTRAINT PK_Menus PRIMARY KEY,
        Nombre nvarchar(150) NOT NULL,
        Ruta nvarchar(300) NOT NULL,
        Orden int NOT NULL,
        Visible bit NOT NULL CONSTRAINT DF_Menus_Visible DEFAULT 1,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Menus_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Menus_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Menus_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Menus_UsuarioModificacion DEFAULT SUSER_SNAME()
    );
END;
GO

IF OBJECT_ID(N'dbo.MenusSub', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MenusSub
    (
        MenuId nvarchar(80) NOT NULL,
        Id nvarchar(80) NOT NULL,
        Nombre nvarchar(150) NOT NULL,
        Ruta nvarchar(300) NOT NULL,
        Pantalla nvarchar(100) NOT NULL,
        Orden int NOT NULL,
        Visible bit NOT NULL CONSTRAINT DF_MenusSub_Visible DEFAULT 1,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_MenusSub_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_MenusSub_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_MenusSub_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_MenusSub_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT PK_MenusSub PRIMARY KEY (MenuId, Id),
        CONSTRAINT FK_MenusSub_Menus_MenuId FOREIGN KEY (MenuId)
            REFERENCES dbo.Menus (Id) ON DELETE CASCADE
    );
END;
GO

/* Roles definidos actualmente en API Back END/Permisos.cs. */
INSERT INTO dbo.Roles (Nombre)
SELECT origen.Nombre
FROM (VALUES (N'administrador'), (N'lectura')) AS origen(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles existente WHERE existente.Nombre = origen.Nombre);

/* Permisos definidos actualmente en API Back END/Permisos.cs. */
INSERT INTO dbo.Permisos (Codigo)
SELECT origen.Codigo
FROM (VALUES
    (N'usuarios.leer'),
    (N'usuarios.crear'),
    (N'usuarios.editar'),
    (N'usuarios.eliminar'),
    (N'roles.leer'),
    (N'resultados.leer'),
    (N'clasificacion.leer')
) AS origen(Codigo)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos existente WHERE existente.Codigo = origen.Codigo);

/* Asociación actual de permisos por rol: administrador tiene todos; lectura solo lectura de usuarios y roles. */
INSERT INTO dbo.RolesPermisos (RolId, PermisoId)
SELECT rol.Id, permiso.Id
FROM dbo.Roles AS rol
CROSS JOIN dbo.Permisos AS permiso
WHERE rol.Nombre = N'administrador'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.RolesPermisos existente
      WHERE existente.RolId = rol.Id AND existente.PermisoId = permiso.Id
  );

INSERT INTO dbo.RolesPermisos (RolId, PermisoId)
SELECT rol.Id, permiso.Id
FROM dbo.Roles AS rol
JOIN dbo.Permisos AS permiso ON permiso.Codigo IN (N'usuarios.leer', N'roles.leer', N'resultados.leer', N'clasificacion.leer')
WHERE rol.Nombre = N'lectura'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.RolesPermisos existente
      WHERE existente.RolId = rol.Id AND existente.PermisoId = permiso.Id
  );

/* Hashes PBKDF2-SHA256 de las credenciales temporales de desarrollo. */
INSERT INTO dbo.Usuarios (Email, Nombre, Estado, PasswordHash)
SELECT origen.Email, origen.Nombre, N'Activo', origen.PasswordHash
FROM (VALUES
    (N'paxblete@gmail.com', N'Pablo Elena', N'pbkdf2-sha256$210000$ubmXpkLEsJ2mebU/lp9unA==$ROFK5UrKLyNUI+MowQU98Df7QGSAwpcMWANIu5pMFHc='),
    (N'paxblete@hotmail.com', N'Juan Ramón', N'pbkdf2-sha256$210000$2+oNU0BtygdJjTcvLWhJ5w==$hEj2QbFMS02wxbCQBC75ZZYk1uSbyji9hx5mdqhzu7g=')
) AS origen(Email, Nombre, PasswordHash)
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Usuarios existente WHERE existente.Email = origen.Email
);

/* Asignación de roles de los usuarios de ejemplo actuales. */
INSERT INTO dbo.UsuariosRoles (UsuarioId, RolId)
SELECT usuario.Id, rol.Id
FROM dbo.Usuarios AS usuario
JOIN dbo.Roles AS rol
    ON (usuario.Email = N'paxblete@gmail.com' AND rol.Nombre = N'administrador')
    OR (usuario.Email = N'paxblete@hotmail.com' AND rol.Nombre = N'lectura')
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.UsuariosRoles existente
    WHERE existente.UsuarioId = usuario.Id AND existente.RolId = rol.Id
);
GO

/* Elementos y submenús definidos actualmente en MenuController.cs. */
INSERT INTO dbo.Menus (Id, Nombre, Ruta, Orden)
SELECT origen.Id, origen.Nombre, origen.Ruta, origen.Orden
FROM (VALUES
    (N'inicio', N'Inicio', N'/inicio', 1),
    (N'administracion', N'Administración', N'/administracion', 2),
    (N'stock', N'Stock', N'/stock', 3),
    (N'futbol', N'F' + NCHAR(250) + N'tbol', N'/futbol', 4)
) AS origen(Id, Nombre, Ruta, Orden)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Menus existente WHERE existente.Id = origen.Id);

INSERT INTO dbo.MenusSub (MenuId, Id, Nombre, Ruta, Pantalla, Orden)
SELECT origen.MenuId, origen.Id, origen.Nombre, origen.Ruta, origen.Pantalla, origen.Orden
FROM (VALUES
    (N'administracion', N'usuarios', N'Usuarios', N'/administracion/usuarios', N'users', 1),
    (N'inicio', N'usuarios', N'Inicio', N'', N'index', 1),
    (N'stock', N'discos', N'Discos', N'/stock/discos', N'discos', 1),
    (N'futbol', N'clasificacion', N'Clasificaci' + NCHAR(243) + N'n', N'/futbol/clasificacion', N'clasificacion', 1),
    (N'futbol', N'resultados', N'Resultados', N'/futbol/resultados', N'resultados', 2)
) AS origen(MenuId, Id, Nombre, Ruta, Pantalla, Orden)
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.MenusSub existente
    WHERE existente.MenuId = origen.MenuId AND existente.Id = origen.Id
);
GO

/* Resumen de los datos iniciales cargados. */
SELECT N'Usuarios' AS Tabla, COUNT_BIG(*) AS Filas FROM dbo.Usuarios
UNION ALL SELECT N'Roles', COUNT_BIG(*) FROM dbo.Roles
UNION ALL SELECT N'Permisos', COUNT_BIG(*) FROM dbo.Permisos
UNION ALL SELECT N'UsuariosRoles', COUNT_BIG(*) FROM dbo.UsuariosRoles
UNION ALL SELECT N'RolesPermisos', COUNT_BIG(*) FROM dbo.RolesPermisos;
GO

SELECT N'Menus' AS Tabla, COUNT_BIG(*) AS Filas FROM dbo.Menus
UNION ALL SELECT N'MenusSub', COUNT_BIG(*) FROM dbo.MenusSub;
GO

SELECT N'Discos' AS Tabla, COUNT_BIG(*) AS Filas FROM dbo.Discos;
GO
