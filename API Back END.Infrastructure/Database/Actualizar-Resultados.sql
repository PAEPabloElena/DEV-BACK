/* Añade la tabla de partidos y el permiso de lectura. Ejecutar conectado a API_Back_END. */
SET XACT_ABORT ON;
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

IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Codigo = N'resultados.leer')
    INSERT INTO dbo.Permisos (Codigo) VALUES (N'resultados.leer');

INSERT INTO dbo.RolesPermisos (RolId, PermisoId)
SELECT rol.Id, permiso.Id
FROM dbo.Roles AS rol
CROSS JOIN dbo.Permisos AS permiso
WHERE rol.Nombre IN (N'administrador', N'lectura')
  AND permiso.Codigo = N'resultados.leer'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.RolesPermisos existente
      WHERE existente.RolId = rol.Id AND existente.PermisoId = permiso.Id
  );
GO

SELECT COUNT_BIG(*) AS PartidosEnResultados FROM dbo.Resultados;
GO
