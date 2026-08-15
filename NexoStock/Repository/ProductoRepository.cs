using Microsoft.Data.SqlClient;
using NexoStock.Models;
using System.Data;

namespace NexoStock.Repository
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la conexión DefaultConnection.");
        }

        // INSERTAR
        public async Task<Producto> AgregarProducto(Producto producto)
        {
            var sql = @"
                INSERT INTO Productos
                (
                    Nombre,
                    Descripcion,
                    Precio,
                    Stock,
                    IdCategoria,
                    Activo
                )
                VALUES
                (
                    @Nombre,
                    @Descripcion,
                    @Precio,
                    @Stock,
                    @IdCategoria,
                    @Activo
                );

                SELECT SCOPE_IDENTITY();
            ";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@Nombre",
                producto.Nombre);

            cmd.Parameters.AddWithValue(
                "@Descripcion",
                (object?)producto.Descripcion ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Precio",
                producto.Precio);

            cmd.Parameters.AddWithValue(
                "@Stock",
                producto.Stock);

            cmd.Parameters.AddWithValue(
                "@IdCategoria",
                producto.IdCategoria);

            cmd.Parameters.AddWithValue(
                "@Activo",
                producto.Activo);

            await con.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            producto.IdProducto =
                Convert.ToInt32(resultado);

            return producto;
        }

        // LISTAR PAGINADO
        public async Task<(List<Producto> productos, int totalRegistros)>
            ObtenerProductosPaginados(
                string nombre,
                decimal precioMinimo,
                int paginaActual,
                int elementosPorPagina)
        {
            var lista = new List<Producto>();
            int total = 0;

            var sql = "dbo.usp_FiltrarProductosPaginados";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@nombre",
                nombre);

            cmd.Parameters.AddWithValue(
                "@precioMinimo",
                precioMinimo);

            cmd.Parameters.AddWithValue(
                "@paginaActual",
                paginaActual);

            cmd.Parameters.AddWithValue(
                "@elementosPorPagina",
                elementosPorPagina);

            await con.OpenAsync();

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var idCategoria = reader.GetInt32(5);

                lista.Add(new Producto
                {
                    IdProducto = reader.GetInt32(0),

                    Nombre = reader.GetString(1),

                    Descripcion = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2),

                    Precio = reader.GetDecimal(3),

                    Stock = reader.GetInt32(4),

                    IdCategoria = idCategoria,

                    Activo = reader.GetBoolean(6),

                    Categoria = new Categoria
                    {
                        IdCategoria = idCategoria,
                        Nombre = reader.GetString(7)
                    }
                });

                total = reader.GetInt32(8);
            }

            return (lista, total);
        }

        // LISTAR TODOS
        public async Task<List<Producto>> ObtenerProductos()
        {
            var lista = new List<Producto>();

            var sql = @"
                SELECT
                    p.IdProducto,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.IdCategoria,
                    p.Activo,
                    c.Nombre AS NombreCategoria
                FROM Productos p
                INNER JOIN Categorias c
                    ON p.IdCategoria = c.IdCategoria
                ORDER BY p.IdProducto DESC;
            ";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            await con.OpenAsync();

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var idCategoria = reader.GetInt32(5);

                lista.Add(new Producto
                {
                    IdProducto = reader.GetInt32(0),

                    Nombre = reader.GetString(1),

                    Descripcion = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2),

                    Precio = reader.GetDecimal(3),

                    Stock = reader.GetInt32(4),

                    IdCategoria = idCategoria,

                    Activo = reader.GetBoolean(6),

                    Categoria = new Categoria
                    {
                        IdCategoria = idCategoria,
                        Nombre = reader.GetString(7)
                    }
                });
            }

            return lista;
        }

        // BUSCAR POR ID
        public async Task<Producto?> ObtenerProductoPorId(int id)
        {
            var sql = @"
                SELECT
                    p.IdProducto,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.IdCategoria,
                    p.Activo,
                    c.Nombre AS NombreCategoria
                FROM Productos p
                INNER JOIN Categorias c
                    ON p.IdCategoria = c.IdCategoria
                WHERE p.IdProducto = @IdProducto;
            ";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@IdProducto",
                id);

            await con.OpenAsync();

            using var reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var idCategoria = reader.GetInt32(5);

                return new Producto
                {
                    IdProducto = reader.GetInt32(0),

                    Nombre = reader.GetString(1),

                    Descripcion = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2),

                    Precio = reader.GetDecimal(3),

                    Stock = reader.GetInt32(4),

                    IdCategoria = idCategoria,

                    Activo = reader.GetBoolean(6),

                    Categoria = new Categoria
                    {
                        IdCategoria = idCategoria,
                        Nombre = reader.GetString(7)
                    }
                };
            }

            return null;
        }

        // ACTUALIZAR
        public async Task<bool> ActualizarProductoAsync(
            Producto producto)
        {
            var sql = @"
                UPDATE Productos
                SET
                    Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    Precio = @Precio,
                    Stock = @Stock,
                    IdCategoria = @IdCategoria,
                    Activo = @Activo
                WHERE IdProducto = @IdProducto;
            ";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@IdProducto",
                producto.IdProducto);

            cmd.Parameters.AddWithValue(
                "@Nombre",
                producto.Nombre);

            cmd.Parameters.AddWithValue(
                "@Descripcion",
                (object?)producto.Descripcion ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Precio",
                producto.Precio);

            cmd.Parameters.AddWithValue(
                "@Stock",
                producto.Stock);

            cmd.Parameters.AddWithValue(
                "@IdCategoria",
                producto.IdCategoria);

            cmd.Parameters.AddWithValue(
                "@Activo",
                producto.Activo);

            await con.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // ELIMINAR
        public async Task<bool> EliminarProductoAsync(int id)
        {
            var sql = @"
                DELETE FROM Productos
                WHERE IdProducto = @IdProducto;
            ";

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@IdProducto",
                id);

            await con.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}