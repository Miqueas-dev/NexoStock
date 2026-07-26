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

        public async Task<(List<Producto> productos, int totalRegistros)>
            ObtenerProductosPaginados(
                string nombre,
                decimal precioMinimo,
                int paginaActual,
                int elementosPorPagina)
        {
            var productos = new List<Producto>();
            var totalRegistros = 0;

            using var conexion = new SqlConnection(_connectionString);
            using var comando = new SqlCommand(
                "dbo.usp_FiltrarProductosPaginados",
                conexion);

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@nombre", nombre);
            comando.Parameters.AddWithValue("@precioMinimo", precioMinimo);
            comando.Parameters.AddWithValue("@paginaActual", paginaActual);
            comando.Parameters.AddWithValue(
                "@elementosPorPagina",
                elementosPorPagina);

            await conexion.OpenAsync();

            using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                var idCategoria = lector.GetInt32(5);

                productos.Add(new Producto
                {
                    IdProducto = lector.GetInt32(0),
                    Nombre = lector.GetString(1),

                    Descripcion = lector.IsDBNull(2)
                        ? null
                        : lector.GetString(2),

                    Precio = lector.GetDecimal(3),
                    Stock = lector.GetInt32(4),
                    IdCategoria = idCategoria,
                    Activo = lector.GetBoolean(6),

                    Categoria = new Categoria
                    {
                        IdCategoria = idCategoria,
                        Nombre = lector.GetString(7)
                    }
                });

                totalRegistros = lector.GetInt32(8);
            }

            return (productos, totalRegistros);
        }
    }
}