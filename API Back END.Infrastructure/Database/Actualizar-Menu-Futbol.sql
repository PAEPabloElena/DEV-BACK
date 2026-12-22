/* Añade Fútbol, Clasificación y Resultados. Ejecutar conectado a API_Back_END. */
SET XACT_ABORT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Id = N'futbol')
    INSERT INTO dbo.Menus (Id, Nombre, Ruta, Orden)
    VALUES (N'futbol', N'F' + NCHAR(250) + N'tbol', N'/futbol', 4);

IF NOT EXISTS (SELECT 1 FROM dbo.MenusSub WHERE MenuId = N'futbol' AND Id = N'clasificacion')
    INSERT INTO dbo.MenusSub (MenuId, Id, Nombre, Ruta, Pantalla, Orden)
    VALUES (N'futbol', N'clasificacion', N'Clasificaci' + NCHAR(243) + N'n', N'/futbol/clasificacion', N'clasificacion', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.MenusSub WHERE MenuId = N'futbol' AND Id = N'resultados')
    INSERT INTO dbo.MenusSub (MenuId, Id, Nombre, Ruta, Pantalla, Orden)
    VALUES (N'futbol', N'resultados', N'Resultados', N'/futbol/resultados', N'resultados', 2);

UPDATE dbo.Menus
SET Nombre = N'F' + NCHAR(250) + N'tbol'
WHERE Id = N'futbol';

UPDATE dbo.MenusSub
SET Nombre = N'Clasificaci' + NCHAR(243) + N'n'
WHERE MenuId = N'futbol' AND Id = N'clasificacion';
GO

SELECT Id, Nombre, Ruta, Orden
FROM dbo.Menus
WHERE Id = N'futbol';

SELECT MenuId, Id, Nombre, Ruta, Pantalla, Orden
FROM dbo.MenusSub
WHERE MenuId = N'futbol'
ORDER BY Orden;
GO
