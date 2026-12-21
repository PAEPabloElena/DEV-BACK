/* Añade el menú Stock y el submenú Discos. Seguro para volver a ejecutar. */
USE [API_Back_END];
GO

SET XACT_ABORT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Id = N'stock')
    INSERT INTO dbo.Menus (Id, Nombre, Ruta, Orden)
    VALUES (N'stock', N'Stock', N'/stock', 3);

IF NOT EXISTS (SELECT 1 FROM dbo.MenusSub WHERE MenuId = N'stock' AND Id = N'discos')
    INSERT INTO dbo.MenusSub (MenuId, Id, Nombre, Ruta, Pantalla, Orden)
    VALUES (N'stock', N'discos', N'Discos', N'/stock/discos', N'discos', 1);
GO

SELECT Id, Nombre, Ruta, Orden
FROM dbo.Menus
WHERE Id = N'stock';

SELECT MenuId, Id, Nombre, Ruta, Pantalla, Orden
FROM dbo.MenusSub
WHERE MenuId = N'stock'
ORDER BY Orden;
GO
