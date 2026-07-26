EXEC dbo.usp_FiltrarProductosPaginados
    @nombre = '',
    @precioMinimo = 0,
    @paginaActual = 1,
    @elementosPorPagina = 5;