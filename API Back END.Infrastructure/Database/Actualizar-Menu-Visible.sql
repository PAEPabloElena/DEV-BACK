/* Añade Visible a menús y submenús; deja todos los registros existentes en true. */
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Menus', N'U') IS NULL
    THROW 50001, 'No existe la tabla dbo.Menus en la base de datos seleccionada.', 1;
IF OBJECT_ID(N'dbo.MenusSub', N'U') IS NULL
    THROW 50002, 'No existe la tabla dbo.MenusSub en la base de datos seleccionada.', 1;
GO

IF COL_LENGTH(N'dbo.Menus', N'Visible') IS NULL
    ALTER TABLE dbo.Menus ADD Visible bit NOT NULL
        CONSTRAINT DF_Menus_Visible DEFAULT (1);
ELSE IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints AS defaults
    INNER JOIN sys.columns AS columns
        ON columns.object_id = defaults.parent_object_id
        AND columns.column_id = defaults.parent_column_id
    WHERE defaults.parent_object_id = OBJECT_ID(N'dbo.Menus')
      AND columns.name = N'Visible'
)
    ALTER TABLE dbo.Menus ADD CONSTRAINT DF_Menus_Visible DEFAULT (1) FOR Visible;

IF COL_LENGTH(N'dbo.MenusSub', N'Visible') IS NULL
    ALTER TABLE dbo.MenusSub ADD Visible bit NOT NULL
        CONSTRAINT DF_MenusSub_Visible DEFAULT (1);
ELSE IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints AS defaults
    INNER JOIN sys.columns AS columns
        ON columns.object_id = defaults.parent_object_id
        AND columns.column_id = defaults.parent_column_id
    WHERE defaults.parent_object_id = OBJECT_ID(N'dbo.MenusSub')
      AND columns.name = N'Visible'
)
    ALTER TABLE dbo.MenusSub ADD CONSTRAINT DF_MenusSub_Visible DEFAULT (1) FOR Visible;
GO

UPDATE dbo.Menus SET Visible = 1 WHERE Visible <> 1;
UPDATE dbo.MenusSub SET Visible = 1 WHERE Visible <> 1;
GO

SELECT N'Menus' AS Tabla, COUNT_BIG(*) AS Registros, SUM(CONVERT(bigint, Visible)) AS Visibles
FROM dbo.Menus
UNION ALL
SELECT N'MenusSub', COUNT_BIG(*), SUM(CONVERT(bigint, Visible))
FROM dbo.MenusSub;
GO
