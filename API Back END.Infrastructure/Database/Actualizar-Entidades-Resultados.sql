/* Crea las entidades normalizadas Temporadas, Jornadas y Partidos. Ejecutar conectado a API_Back_END. */
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Temporadas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Temporadas
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Temporadas PRIMARY KEY,
        Temporada nvarchar(20) NOT NULL,
        Competicion nvarchar(200) NOT NULL,
        Grupo int NOT NULL,
        TotalJornadas int NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Temporadas_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Temporadas_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Temporadas_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Temporadas_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_Temporadas_Grupo CHECK (Grupo > 0),
        CONSTRAINT CK_Temporadas_TotalJornadas CHECK (TotalJornadas > 0),
        CONSTRAINT UQ_Temporadas_Competicion UNIQUE (Temporada, Competicion, Grupo)
    );
END;
GO

IF OBJECT_ID(N'dbo.Jornadas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Jornadas
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Jornadas PRIMARY KEY,
        TemporadaId int NOT NULL,
        Numero int NOT NULL,
        Fecha date NOT NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Jornadas_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Jornadas_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Jornadas_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Jornadas_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_Jornadas_Numero CHECK (Numero > 0),
        CONSTRAINT UQ_Jornadas_TemporadaNumero UNIQUE (TemporadaId, Numero),
        CONSTRAINT FK_Jornadas_Temporadas FOREIGN KEY (TemporadaId)
            REFERENCES dbo.Temporadas(Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.Partidos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Partidos
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Partidos PRIMARY KEY,
        JornadaId int NOT NULL,
        Local nvarchar(200) NOT NULL,
        Visitante nvarchar(200) NOT NULL,
        Hora time(0) NOT NULL,
        Campo nvarchar(250) NOT NULL,
        Resultado nvarchar(20) NULL,
        FechaInsercion datetime2(7) NOT NULL CONSTRAINT DF_Partidos_FechaInsercion DEFAULT SYSUTCDATETIME(),
        FechaModificacion datetime2(7) NOT NULL CONSTRAINT DF_Partidos_FechaModificacion DEFAULT SYSUTCDATETIME(),
        UsuarioCreacion nvarchar(256) NOT NULL CONSTRAINT DF_Partidos_UsuarioCreacion DEFAULT SUSER_SNAME(),
        UsuarioModificacion nvarchar(256) NOT NULL CONSTRAINT DF_Partidos_UsuarioModificacion DEFAULT SUSER_SNAME(),
        CONSTRAINT UQ_Partidos_JornadaEquipos UNIQUE (JornadaId, Local, Visitante),
        CONSTRAINT FK_Partidos_Jornadas FOREIGN KEY (JornadaId)
            REFERENCES dbo.Jornadas(Id) ON DELETE CASCADE
    );
END;
GO
