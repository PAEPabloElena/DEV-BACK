/* Añade la tabla de discos a una base existente. Seguro para volver a ejecutar. */
USE [API_Back_END];
GO

SET XACT_ABORT ON;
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

SELECT COUNT_BIG(*) AS DiscosRegistrados FROM dbo.Discos;
GO
