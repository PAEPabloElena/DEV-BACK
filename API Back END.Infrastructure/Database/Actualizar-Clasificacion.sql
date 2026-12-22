tabl/* Añade instantáneas JSON de clasificación y el permiso de lectura. Ejecutar conectado a API_Back_END. */
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Clasificacion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clasificacion
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clasificacion PRIMARY KEY,
        CodigoCompeticion nvarchar(50) NOT NULL,
        CodigoGrupo nvarchar(50) NOT NULL,
        Jornada int NOT NULL,
        Competicion nvarchar(200) NOT NULL,
        Grupo nvarchar(250) NOT NULL,
        FechaJornada date NOT NULL,
        DatosJson nvarchar(max) NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Clasificacion_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Clasificacion_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Clasificacion_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Clasificacion_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_Clasificacion_Jornada CHECK (Jornada > 0),
        CONSTRAINT CK_Clasificacion_DatosJson CHECK (ISJSON(DatosJson) = 1)
    );
    CREATE UNIQUE INDEX IX_Clasificacion_Competicion_Grupo_Jornada
        ON dbo.Clasificacion (CodigoCompeticion, CodigoGrupo, Jornada);
END;
GO

IF COL_LENGTH(N'dbo.Clasificacion', N'Estado') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Estado nvarchar(20) NOT NULL CONSTRAINT DF_Clasificacion_Estado DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'SesionOk') IS NULL
    ALTER TABLE dbo.Clasificacion ADD SesionOk nvarchar(20) NOT NULL CONSTRAINT DF_Clasificacion_SesionOk DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'TipoCompeticion') IS NULL
    ALTER TABLE dbo.Clasificacion ADD TipoCompeticion nvarchar(20) NOT NULL CONSTRAINT DF_Clasificacion_TipoCompeticion DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'CodeEquipo') IS NULL
    ALTER TABLE dbo.Clasificacion ADD CodeEquipo nvarchar(50) NOT NULL CONSTRAINT DF_Clasificacion_CodeEquipo DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'Posicion') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Posicion int NOT NULL CONSTRAINT DF_Clasificacion_Posicion DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Nombre') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Nombre nvarchar(200) NOT NULL CONSTRAINT DF_Clasificacion_Nombre DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'UrlImagen') IS NULL
    ALTER TABLE dbo.Clasificacion ADD UrlImagen nvarchar(500) NOT NULL CONSTRAINT DF_Clasificacion_UrlImagen DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'Color') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Color nvarchar(20) NOT NULL CONSTRAINT DF_Clasificacion_Color DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'Jugados') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Jugados int NOT NULL CONSTRAINT DF_Clasificacion_Jugados DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Ganados') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Ganados int NOT NULL CONSTRAINT DF_Clasificacion_Ganados DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Perdidos') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Perdidos int NOT NULL CONSTRAINT DF_Clasificacion_Perdidos DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Empatados') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Empatados int NOT NULL CONSTRAINT DF_Clasificacion_Empatados DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Penaltis') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Penaltis int NOT NULL CONSTRAINT DF_Clasificacion_Penaltis DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GolesFavor') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GolesFavor int NOT NULL CONSTRAINT DF_Clasificacion_GolesFavor DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GolesContra') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GolesContra int NOT NULL CONSTRAINT DF_Clasificacion_GolesContra DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'JugadosCasa') IS NULL
    ALTER TABLE dbo.Clasificacion ADD JugadosCasa int NOT NULL CONSTRAINT DF_Clasificacion_JugadosCasa DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GanadosCasa') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GanadosCasa int NOT NULL CONSTRAINT DF_Clasificacion_GanadosCasa DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'EmpatadosCasa') IS NULL
    ALTER TABLE dbo.Clasificacion ADD EmpatadosCasa int NOT NULL CONSTRAINT DF_Clasificacion_EmpatadosCasa DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GanadosPenaltiCasa') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GanadosPenaltiCasa int NOT NULL CONSTRAINT DF_Clasificacion_GanadosPenaltiCasa DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'PerdidosCasa') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PerdidosCasa int NOT NULL CONSTRAINT DF_Clasificacion_PerdidosCasa DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'JugadosFuera') IS NULL
    ALTER TABLE dbo.Clasificacion ADD JugadosFuera int NOT NULL CONSTRAINT DF_Clasificacion_JugadosFuera DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GanadosFuera') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GanadosFuera int NOT NULL CONSTRAINT DF_Clasificacion_GanadosFuera DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'EmpatadosFuera') IS NULL
    ALTER TABLE dbo.Clasificacion ADD EmpatadosFuera int NOT NULL CONSTRAINT DF_Clasificacion_EmpatadosFuera DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'GanadosPenaltiFuera') IS NULL
    ALTER TABLE dbo.Clasificacion ADD GanadosPenaltiFuera int NOT NULL CONSTRAINT DF_Clasificacion_GanadosPenaltiFuera DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'PerdidosFuera') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PerdidosFuera int NOT NULL CONSTRAINT DF_Clasificacion_PerdidosFuera DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Puntos') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Puntos int NOT NULL CONSTRAINT DF_Clasificacion_Puntos DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'PuntosSancion') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PuntosSancion int NOT NULL CONSTRAINT DF_Clasificacion_PuntosSancion DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'PuntosLocal') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PuntosLocal int NOT NULL CONSTRAINT DF_Clasificacion_PuntosLocal DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'PuntosVisitante') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PuntosVisitante int NOT NULL CONSTRAINT DF_Clasificacion_PuntosVisitante DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'MostrarCoeficiente') IS NULL
    ALTER TABLE dbo.Clasificacion ADD MostrarCoeficiente int NOT NULL CONSTRAINT DF_Clasificacion_MostrarCoeficiente DEFAULT 0;
IF COL_LENGTH(N'dbo.Clasificacion', N'Coeficiente') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Coeficiente nvarchar(100) NOT NULL CONSTRAINT DF_Clasificacion_Coeficiente DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'RachaJson') IS NULL
    ALTER TABLE dbo.Clasificacion ADD RachaJson nvarchar(max) NOT NULL CONSTRAINT DF_Clasificacion_RachaJson DEFAULT N'[]';
IF COL_LENGTH(N'dbo.Clasificacion', N'Host') IS NULL
    ALTER TABLE dbo.Clasificacion ADD Host nvarchar(500) NOT NULL CONSTRAINT DF_Clasificacion_Host DEFAULT N'';
IF COL_LENGTH(N'dbo.Clasificacion', N'PromocionesJson') IS NULL
    ALTER TABLE dbo.Clasificacion ADD PromocionesJson nvarchar(max) NOT NULL CONSTRAINT DF_Clasificacion_PromocionesJson DEFAULT N'[]';
IF COL_LENGTH(N'dbo.Clasificacion', N'DatosJson') IS NULL
    ALTER TABLE dbo.Clasificacion ADD DatosJson nvarchar(max) NOT NULL CONSTRAINT DF_Clasificacion_DatosJson DEFAULT N'{}';
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Clasificacion_Competicion_Grupo_Jornada' AND object_id = OBJECT_ID(N'dbo.Clasificacion'))
    DROP INDEX IX_Clasificacion_Competicion_Grupo_Jornada ON dbo.Clasificacion;
DELETE FROM dbo.Clasificacion WHERE CodeEquipo = N'' OR CodeEquipo IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Clasificacion_Equipo' AND object_id = OBJECT_ID(N'dbo.Clasificacion'))
    CREATE UNIQUE INDEX IX_Clasificacion_Equipo
        ON dbo.Clasificacion (CodigoCompeticion, CodigoGrupo, Jornada, CodeEquipo);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Codigo = N'clasificacion.leer')
    INSERT INTO dbo.Permisos (Codigo) VALUES (N'clasificacion.leer');

INSERT INTO dbo.RolesPermisos (RolId, PermisoId)
SELECT rol.Id, permiso.Id
FROM dbo.Roles AS rol
CROSS JOIN dbo.Permisos AS permiso
WHERE rol.Nombre IN (N'administrador', N'lectura')
  AND permiso.Codigo = N'clasificacion.leer'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.RolesPermisos existente
      WHERE existente.RolId = rol.Id AND existente.PermisoId = permiso.Id
  );
GO

SELECT COUNT_BIG(*) AS ClasificacionesGuardadas FROM dbo.Clasificacion;
GO
                                            ha