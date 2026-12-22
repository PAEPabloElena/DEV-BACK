/*
    Copia los datos y luego los elimina fisicamente de:
    Temporadas, Jornadas, Partidos, Resultados y Clasificacion.

    El respaldo queda en tablas dentro de esta misma base de datos.
    No sustituye un backup externo o la recuperacion PITR de Azure SQL.
    @ConfirmarBorrado y @PrefijoBackup los proporciona la aplicacion.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF ISNULL(@ConfirmarBorrado, 0) <> 1
    THROW 51000, 'Confirma el borrado para eliminar todas las filas.', 1;
IF NULLIF(LTRIM(RTRIM(@PrefijoBackup)), N'') IS NULL
    THROW 51000, 'El prefijo del backup es obligatorio.', 1;

DECLARE @SqlBackup nvarchar(max);
DECLARE @Filas bigint;
DECLARE @Eliminados table (Tabla sysname NOT NULL, Filas bigint NOT NULL);

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Temporadas', N'U') IS NULL
        THROW 51000, 'No existe la tabla dbo.Temporadas.', 1;
    IF OBJECT_ID(N'dbo.Jornadas', N'U') IS NULL
        THROW 51000, 'No existe la tabla dbo.Jornadas.', 1;
    IF OBJECT_ID(N'dbo.Partidos', N'U') IS NULL
        THROW 51000, 'No existe la tabla dbo.Partidos.', 1;
    IF OBJECT_ID(N'dbo.Resultados', N'U') IS NULL
        THROW 51000, 'No existe la tabla dbo.Resultados.', 1;
    IF OBJECT_ID(N'dbo.Clasificacion', N'U') IS NULL
        THROW 51000, 'No existe la tabla dbo.Clasificacion.', 1;

    SET @SqlBackup =
        N'SELECT * INTO dbo.' + QUOTENAME(@PrefijoBackup + N'_Temporadas')
        + N' FROM dbo.Temporadas;'
        + N'SELECT * INTO dbo.' + QUOTENAME(@PrefijoBackup + N'_Jornadas')
        + N' FROM dbo.Jornadas;'
        + N'SELECT * INTO dbo.' + QUOTENAME(@PrefijoBackup + N'_Partidos')
        + N' FROM dbo.Partidos;'
        + N'SELECT * INTO dbo.' + QUOTENAME(@PrefijoBackup + N'_Resultados')
        + N' FROM dbo.Resultados;'
        + N'SELECT * INTO dbo.' + QUOTENAME(@PrefijoBackup + N'_Clasificacion')
        + N' FROM dbo.Clasificacion;';

    EXEC sys.sp_executesql @SqlBackup;

    DELETE FROM dbo.Partidos;
    SET @Filas = @@ROWCOUNT;
    INSERT INTO @Eliminados (Tabla, Filas) VALUES (N'Partidos', @Filas);

    DELETE FROM dbo.Jornadas;
    SET @Filas = @@ROWCOUNT;
    INSERT INTO @Eliminados (Tabla, Filas) VALUES (N'Jornadas', @Filas);

    DELETE FROM dbo.Temporadas;
    SET @Filas = @@ROWCOUNT;
    INSERT INTO @Eliminados (Tabla, Filas) VALUES (N'Temporadas', @Filas);

    DELETE FROM dbo.Resultados;
    SET @Filas = @@ROWCOUNT;
    INSERT INTO @Eliminados (Tabla, Filas) VALUES (N'Resultados', @Filas);

    DELETE FROM dbo.Clasificacion;
    SET @Filas = @@ROWCOUNT;
    INSERT INTO @Eliminados (Tabla, Filas) VALUES (N'Clasificacion', @Filas);

    COMMIT TRANSACTION;

    PRINT N'Respaldos creados con el prefijo: ' + @PrefijoBackup;
    SELECT Tabla, Filas AS FilasEliminadas FROM @Eliminados;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
