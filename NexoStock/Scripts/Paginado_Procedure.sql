CREATE OR ALTER PROCEDURE dbo.usp_FiltrarProductosPaginados
    @nombre NVARCHAR(120) = N'',
    @precioMinimo DECIMAL(10,2) = 0,
    @paginaActual INT = 1,
    @elementosPorPagina INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    SET @nombre = LTRIM(RTRIM(ISNULL(@nombre, N'')));

    IF @precioMinimo < 0
        SET @precioMinimo = 0;

    IF @paginaActual < 1
        SET @paginaActual = 1;

    IF @elementosPorPagina < 1
        SET @elementosPorPagina = 5;

    ;WITH ProductosFiltrados AS
    (
        SELECT
            p.IdProducto,
            p.Nombre,
            p.Descripcion,
            p.Precio,
            p.Stock,
            p.IdCategoria,
            p.Activo,
            c.Nombre AS NombreCategoria,
            COUNT(*) OVER() AS TotalRegistros
        FROM Productos AS p
        INNER JOIN Categorias AS c
            ON c.IdCategoria = p.IdCategoria
        WHERE
            p.Nombre LIKE N'%' + @nombre + N'%'
            AND p.Precio >= @precioMinimo
    )
    SELECT
        IdProducto,
        Nombre,
        Descripcion,
        Precio,
        Stock,
        IdCategoria,
        Activo,
        NombreCategoria,
        TotalRegistros
    FROM ProductosFiltrados
    ORDER BY IdProducto
    OFFSET
        (@paginaActual - 1) * @elementosPorPagina
        ROWS
    FETCH NEXT
        @elementosPorPagina
        ROWS ONLY;
END;
GO