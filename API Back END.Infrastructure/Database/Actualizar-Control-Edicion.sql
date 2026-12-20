/*
   Simplifica el esquema de API_Back_END: elimina el historial temporal/auditoría
   anterior y añade cuatro campos de control a las tablas de Infrastructure.
   Los campos nuevos de los registros existentes quedan con la fecha y usuario
   que ejecuta esta actualización.
*/
USE [API_Back_END];
GO

/* Conserva la tabla existente y la renombra al nombre acordado. */
IF OBJECT_ID(N'dbo.Submenus', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.MenusSub', N'U') IS NULL
    EXEC sys.sp_rename N'dbo.Submenus', N'MenusSub';
GO

/* Elimina los triggers de auditoría detallada. */
DROP TRIGGER IF EXISTS dbo.TR_Auditoria_Usuarios;
DROP TRIGGER IF EXISTS dbo.TR_Auditoria_Roles;
DROP TRIGGER IF EXISTS dbo.TR_Auditoria_Permisos;
DROP TRIGGER IF EXISTS dbo.TR_Auditoria_UsuariosRoles;
DROP TRIGGER IF EXISTS dbo.TR_Auditoria_RolesPermisos;
GO

/* Desactiva temporal tables, si estaban activadas. */
IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.Usuarios') AND temporal_type = 2)
    ALTER TABLE dbo.Usuarios SET (SYSTEM_VERSIONING = OFF);
IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.Roles') AND temporal_type = 2)
    ALTER TABLE dbo.Roles SET (SYSTEM_VERSIONING = OFF);
IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.Permisos') AND temporal_type = 2)
    ALTER TABLE dbo.Permisos SET (SYSTEM_VERSIONING = OFF);
IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.UsuariosRoles') AND temporal_type = 2)
    ALTER TABLE dbo.UsuariosRoles SET (SYSTEM_VERSIONING = OFF);
IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.RolesPermisos') AND temporal_type = 2)
    ALTER TABLE dbo.RolesPermisos SET (SYSTEM_VERSIONING = OFF);
GO

/* Quita los periodos y las columnas temporales generadas. */
IF EXISTS (SELECT 1 FROM sys.periods WHERE object_id = OBJECT_ID(N'dbo.Usuarios'))
    ALTER TABLE dbo.Usuarios DROP PERIOD FOR SYSTEM_TIME;
IF EXISTS (SELECT 1 FROM sys.periods WHERE object_id = OBJECT_ID(N'dbo.Roles'))
    ALTER TABLE dbo.Roles DROP PERIOD FOR SYSTEM_TIME;
IF EXISTS (SELECT 1 FROM sys.periods WHERE object_id = OBJECT_ID(N'dbo.Permisos'))
    ALTER TABLE dbo.Permisos DROP PERIOD FOR SYSTEM_TIME;
IF EXISTS (SELECT 1 FROM sys.periods WHERE object_id = OBJECT_ID(N'dbo.UsuariosRoles'))
    ALTER TABLE dbo.UsuariosRoles DROP PERIOD FOR SYSTEM_TIME;
IF EXISTS (SELECT 1 FROM sys.periods WHERE object_id = OBJECT_ID(N'dbo.RolesPermisos'))
    ALTER TABLE dbo.RolesPermisos DROP PERIOD FOR SYSTEM_TIME;
GO

ALTER TABLE dbo.Usuarios DROP CONSTRAINT IF EXISTS DF_Usuarios_ValidFrom;
ALTER TABLE dbo.Usuarios DROP CONSTRAINT IF EXISTS DF_Usuarios_ValidTo;
ALTER TABLE dbo.Roles DROP CONSTRAINT IF EXISTS DF_Roles_ValidFrom;
ALTER TABLE dbo.Roles DROP CONSTRAINT IF EXISTS DF_Roles_ValidTo;
ALTER TABLE dbo.Permisos DROP CONSTRAINT IF EXISTS DF_Permisos_ValidFrom;
ALTER TABLE dbo.Permisos DROP CONSTRAINT IF EXISTS DF_Permisos_ValidTo;
ALTER TABLE dbo.UsuariosRoles DROP CONSTRAINT IF EXISTS DF_UsuariosRoles_ValidFrom;
ALTER TABLE dbo.UsuariosRoles DROP CONSTRAINT IF EXISTS DF_UsuariosRoles_ValidTo;
ALTER TABLE dbo.RolesPermisos DROP CONSTRAINT IF EXISTS DF_RolesPermisos_ValidFrom;
ALTER TABLE dbo.RolesPermisos DROP CONSTRAINT IF EXISTS DF_RolesPermisos_ValidTo;
GO

IF COL_LENGTH(N'dbo.Usuarios', N'ValidFrom') IS NOT NULL ALTER TABLE dbo.Usuarios DROP COLUMN ValidFrom;
IF COL_LENGTH(N'dbo.Usuarios', N'ValidTo') IS NOT NULL ALTER TABLE dbo.Usuarios DROP COLUMN ValidTo;
IF COL_LENGTH(N'dbo.Roles', N'ValidFrom') IS NOT NULL ALTER TABLE dbo.Roles DROP COLUMN ValidFrom;
IF COL_LENGTH(N'dbo.Roles', N'ValidTo') IS NOT NULL ALTER TABLE dbo.Roles DROP COLUMN ValidTo;
IF COL_LENGTH(N'dbo.Permisos', N'ValidFrom') IS NOT NULL ALTER TABLE dbo.Permisos DROP COLUMN ValidFrom;
IF COL_LENGTH(N'dbo.Permisos', N'ValidTo') IS NOT NULL ALTER TABLE dbo.Permisos DROP COLUMN ValidTo;
IF COL_LENGTH(N'dbo.UsuariosRoles', N'ValidFrom') IS NOT NULL ALTER TABLE dbo.UsuariosRoles DROP COLUMN ValidFrom;
IF COL_LENGTH(N'dbo.UsuariosRoles', N'ValidTo') IS NOT NULL ALTER TABLE dbo.UsuariosRoles DROP COLUMN ValidTo;
IF COL_LENGTH(N'dbo.RolesPermisos', N'ValidFrom') IS NOT NULL ALTER TABLE dbo.RolesPermisos DROP COLUMN ValidFrom;
IF COL_LENGTH(N'dbo.RolesPermisos', N'ValidTo') IS NOT NULL ALTER TABLE dbo.RolesPermisos DROP COLUMN ValidTo;
GO

/* Ya no se necesitan las tablas de historial ni la tabla de eventos. */
DROP TABLE IF EXISTS dbo.UsuariosHistory;
DROP TABLE IF EXISTS dbo.RolesHistory;
DROP TABLE IF EXISTS dbo.PermisosHistory;
DROP TABLE IF EXISTS dbo.UsuariosRolesHistory;
DROP TABLE IF EXISTS dbo.RolesPermisosHistory;
DROP TABLE IF EXISTS dbo.AuditoriaCambios;
GO

/* Añade control de edición a Usuarios. */
IF COL_LENGTH(N'dbo.Usuarios', N'FechaInsercion') IS NULL
    ALTER TABLE dbo.Usuarios ADD FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Usuarios_FechaInsercion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Usuarios', N'FechaModificacion') IS NULL
    ALTER TABLE dbo.Usuarios ADD FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Usuarios_FechaModificacion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Usuarios', N'UsuarioCreacion') IS NULL
    ALTER TABLE dbo.Usuarios ADD UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Usuarios_UsuarioCreacion DEFAULT SUSER_SNAME();
IF COL_LENGTH(N'dbo.Usuarios', N'UsuarioModificacion') IS NULL
    ALTER TABLE dbo.Usuarios ADD UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Usuarios_UsuarioModificacion DEFAULT SUSER_SNAME();

/* Añade control de edición a Roles. */
IF COL_LENGTH(N'dbo.Roles', N'FechaInsercion') IS NULL
    ALTER TABLE dbo.Roles ADD FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Roles_FechaInsercion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Roles', N'FechaModificacion') IS NULL
    ALTER TABLE dbo.Roles ADD FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Roles_FechaModificacion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Roles', N'UsuarioCreacion') IS NULL
    ALTER TABLE dbo.Roles ADD UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Roles_UsuarioCreacion DEFAULT SUSER_SNAME();
IF COL_LENGTH(N'dbo.Roles', N'UsuarioModificacion') IS NULL
    ALTER TABLE dbo.Roles ADD UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Roles_UsuarioModificacion DEFAULT SUSER_SNAME();

/* Añade control de edición a Permisos. */
IF COL_LENGTH(N'dbo.Permisos', N'FechaInsercion') IS NULL
    ALTER TABLE dbo.Permisos ADD FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Permisos_FechaInsercion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Permisos', N'FechaModificacion') IS NULL
    ALTER TABLE dbo.Permisos ADD FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Permisos_FechaModificacion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.Permisos', N'UsuarioCreacion') IS NULL
    ALTER TABLE dbo.Permisos ADD UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Permisos_UsuarioCreacion DEFAULT SUSER_SNAME();
IF COL_LENGTH(N'dbo.Permisos', N'UsuarioModificacion') IS NULL
    ALTER TABLE dbo.Permisos ADD UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Permisos_UsuarioModificacion DEFAULT SUSER_SNAME();

/* Añade control de edición a UsuariosRoles. */
IF COL_LENGTH(N'dbo.UsuariosRoles', N'FechaInsercion') IS NULL
    ALTER TABLE dbo.UsuariosRoles ADD FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_UsuariosRoles_FechaInsercion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.UsuariosRoles', N'FechaModificacion') IS NULL
    ALTER TABLE dbo.UsuariosRoles ADD FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_UsuariosRoles_FechaModificacion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.UsuariosRoles', N'UsuarioCreacion') IS NULL
    ALTER TABLE dbo.UsuariosRoles ADD UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_UsuariosRoles_UsuarioCreacion DEFAULT SUSER_SNAME();
IF COL_LENGTH(N'dbo.UsuariosRoles', N'UsuarioModificacion') IS NULL
    ALTER TABLE dbo.UsuariosRoles ADD UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_UsuariosRoles_UsuarioModificacion DEFAULT SUSER_SNAME();

/* Añade control de edición a RolesPermisos. */
IF COL_LENGTH(N'dbo.RolesPermisos', N'FechaInsercion') IS NULL
    ALTER TABLE dbo.RolesPermisos ADD FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_RolesPermisos_FechaInsercion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.RolesPermisos', N'FechaModificacion') IS NULL
    ALTER TABLE dbo.RolesPermisos ADD FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_RolesPermisos_FechaModificacion DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.RolesPermisos', N'UsuarioCreacion') IS NULL
    ALTER TABLE dbo.RolesPermisos ADD UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_RolesPermisos_UsuarioCreacion DEFAULT SUSER_SNAME();
IF COL_LENGTH(N'dbo.RolesPermisos', N'UsuarioModificacion') IS NULL
    ALTER TABLE dbo.RolesPermisos ADD UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_RolesPermisos_UsuarioModificacion DEFAULT SUSER_SNAME();
GO

/* Añade y carga los menús y submenús que actualmente devuelve MenuController. */
IF OBJECT_ID(N'dbo.Menus', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Menus
    (
        Id nvarchar(80) NOT NULL CONSTRAINT PK_Menus PRIMARY KEY,
        Nombre nvarchar(150) NOT NULL,
        Ruta nvarchar(300) NOT NULL,
        Orden int NOT NULL CONSTRAINT DF_Menus_Orden DEFAULT 0,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Menus_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Menus_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Menus_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Menus_UsuarioModificacion DEFAULT SUSER_SNAME()
    );
END;

IF OBJECT_ID(N'dbo.MenusSub', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MenusSub
    (
        MenuId nvarchar(80) NOT NULL,
        Id nvarchar(80) NOT NULL,
        Nombre nvarchar(150) NOT NULL,
        Ruta nvarchar(300) NOT NULL,
        Pantalla nvarchar(100) NOT NULL,
        Orden int NOT NULL CONSTRAINT DF_MenusSub_Orden DEFAULT 0,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_MenusSub_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_MenusSub_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_MenusSub_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_MenusSub_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT PK_MenusSub PRIMARY KEY (MenuId, Id),
        CONSTRAINT FK_MenusSub_Menus_MenuId FOREIGN KEY (MenuId)
            REFERENCES dbo.Menus (Id) ON DELETE CASCADE
    );
END;

IF COL_LENGTH(N'dbo.Menus', N'Orden') IS NULL
    ALTER TABLE dbo.Menus ADD Orden int NOT NULL CONSTRAINT DF_Menus_Orden DEFAULT 0;
IF COL_LENGTH(N'dbo.MenusSub', N'Orden') IS NULL
    ALTER TABLE dbo.MenusSub ADD Orden int NOT NULL CONSTRAINT DF_MenusSub_Orden DEFAULT 0;
GO

INSERT INTO dbo.Menus (Id, Nombre, Ruta, Orden)
SELECT origen.Id, origen.Nombre, origen.Ruta, origen.Orden
FROM (VALUES
    (N'inicio', N'Inicio', N'/inicio', 1),
    (N'administracion', N'Administración', N'/administracion', 2)
) AS origen(Id, Nombre, Ruta, Orden)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Menus existente WHERE existente.Id = origen.Id);

INSERT INTO dbo.MenusSub (MenuId, Id, Nombre, Ruta, Pantalla, Orden)
SELECT origen.MenuId, origen.Id, origen.Nombre, origen.Ruta, origen.Pantalla, origen.Orden
FROM (VALUES
    (N'administracion', N'usuarios', N'Usuarios', N'/administracion/usuarios', N'users', 1),
    (N'inicio', N'usuarios', N'Inicio', N'', N'index', 1)
) AS origen(MenuId, Id, Nombre, Ruta, Pantalla, Orden)
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.MenusSub existente
    WHERE existente.MenuId = origen.MenuId AND existente.Id = origen.Id
);

UPDATE dbo.Menus SET Orden = 1 WHERE Id = N'inicio' AND Orden = 0;
UPDATE dbo.Menus SET Orden = 2 WHERE Id = N'administracion' AND Orden = 0;
UPDATE dbo.MenusSub SET Orden = 1 WHERE Orden = 0;
GO

SELECT t.name AS Tabla, c.name AS Campo
FROM sys.tables AS t
JOIN sys.columns AS c ON c.object_id = t.object_id
WHERE t.name IN (N'Usuarios', N'Roles', N'Permisos', N'UsuariosRoles', N'RolesPermisos', N'Menus', N'MenusSub')
  AND c.name IN (N'FechaInsercion', N'FechaModificacion', N'UsuarioCreacion', N'UsuarioModificacion')
ORDER BY t.name, c.column_id;
GO
