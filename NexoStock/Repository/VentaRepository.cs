using Microsoft.EntityFrameworkCore;

using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Models.ViewModels;

namespace NexoStock.Repository
{
    public class VentaRepository
    {
        private readonly AppDbContext _context;

        public VentaRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public class ResultadoOperacion
        {
            public bool Exito { get; set; }

            public string Mensaje { get; set; }
                = string.Empty;
        }


        public async Task<ResultadoOperacion>
            RegistrarVentaAsync(
                RegistrarVentaViewModel modelo,
                string idUsuario)
        {
            if (
                modelo.Detalles == null ||
                !modelo.Detalles.Any()
            )
            {
                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "Debe agregar al menos un producto a la venta."
                };
            }


            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(cliente =>
                    cliente.IdCliente == modelo.IdCliente);

            if (cliente == null)
            {
                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "El cliente seleccionado no existe."
                };
            }


            if (!cliente.Activo)
            {
                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "El cliente seleccionado se encuentra inactivo."
                };
            }


            var usuarioExiste =
                await _context.Users
                    .AnyAsync(usuario =>
                        usuario.Id == idUsuario);

            if (!usuarioExiste)
            {
                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "El usuario que registra la venta no es válido."
                };
            }


            /*
             * Evitar repetir el mismo producto
             * dentro de la venta.
             */
            var productosDuplicados =
                modelo.Detalles
                    .GroupBy(detalle =>
                        detalle.IdProducto)
                    .Any(grupo =>
                        grupo.Count() > 1);

            if (productosDuplicados)
            {
                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "La venta contiene productos duplicados."
                };
            }


            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();


            try
            {
                /*
                 * Aquí guardaremos los productos
                 * ya validados para no consultarlos
                 * tres veces.
                 */
                var productosVenta =
                    new Dictionary<int, Producto>();


                decimal totalVenta = 0;


                // ============================================
                // VALIDAR PRODUCTOS
                // ============================================

                foreach (var detalle in modelo.Detalles)
                {
                    if (detalle.Cantidad <= 0)
                    {
                        await transaction
                            .RollbackAsync();

                        return new ResultadoOperacion
                        {
                            Exito = false,
                            Mensaje =
                                "Todas las cantidades deben ser mayores a cero."
                        };
                    }


                    var producto =
                        await _context.Productos
                            .FirstOrDefaultAsync(
                                producto =>
                                    producto.IdProducto ==
                                    detalle.IdProducto);


                    if (producto == null)
                    {
                        await transaction
                            .RollbackAsync();

                        return new ResultadoOperacion
                        {
                            Exito = false,
                            Mensaje =
                                "Uno de los productos seleccionados ya no existe."
                        };
                    }


                    if (!producto.Activo)
                    {
                        await transaction
                            .RollbackAsync();

                        return new ResultadoOperacion
                        {
                            Exito = false,
                            Mensaje =
                                $"El producto {producto.Nombre} se encuentra inactivo."
                        };
                    }


                    if (producto.Stock <= 0)
                    {
                        await transaction
                            .RollbackAsync();

                        return new ResultadoOperacion
                        {
                            Exito = false,
                            Mensaje =
                                $"El producto {producto.Nombre} no tiene stock disponible."
                        };
                    }


                    if (
                        detalle.Cantidad >
                        producto.Stock
                    )
                    {
                        await transaction
                            .RollbackAsync();

                        return new ResultadoOperacion
                        {
                            Exito = false,
                            Mensaje =
                                $"Stock insuficiente para {producto.Nombre}. " +
                                $"Disponible: {producto.Stock}."
                        };
                    }


                    productosVenta[
                        producto.IdProducto
                    ] = producto;


                    totalVenta +=
                        producto.Precio
                        * detalle.Cantidad;
                }


                // ============================================
                // CABECERA
                // ============================================

                var venta = new Venta
                {
                    IdCliente =
                        modelo.IdCliente,

                    IdUsuario =
                        idUsuario,

                    FechaVenta =
                        DateTime.Now,

                    Total =
                        totalVenta,

                    Estado =
                        true
                };


                _context.Ventas.Add(
                    venta);


                await _context
                    .SaveChangesAsync();


                // ============================================
                // DETALLE + STOCK
                // ============================================

                foreach (var detalle in modelo.Detalles)
                {
                    var producto =
                        productosVenta[
                            detalle.IdProducto
                        ];


                    var subtotal =
                        producto.Precio
                        * detalle.Cantidad;


                    var detalleVenta =
                        new DetalleVenta
                        {
                            IdVenta =
                                venta.IdVenta,

                            IdProducto =
                                producto.IdProducto,

                            Cantidad =
                                detalle.Cantidad,

                            PrecioUnitario =
                                producto.Precio,

                            Subtotal =
                                subtotal
                        };


                    _context.DetallesVenta.Add(
                        detalleVenta);


                    producto.Stock -=
                        detalle.Cantidad;
                }


                await _context
                    .SaveChangesAsync();


                await transaction
                    .CommitAsync();


                return new ResultadoOperacion
                {
                    Exito = true,
                    Mensaje =
                        $"Venta #{venta.IdVenta} registrada correctamente."
                };
            }
            catch (DbUpdateException)
            {
                await transaction
                    .RollbackAsync();


                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "No se pudo guardar la venta debido a un problema con la base de datos."
                };
            }
            catch (Exception)
            {
                await transaction
                    .RollbackAsync();


                return new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje =
                        "Ocurrió un error inesperado al registrar la venta."
                };
            }
        }


        public async Task<List<Venta>>
            ListarVentasAsync()
        {
            return await _context.Ventas
                .Include(venta =>
                    venta.Cliente)
                .Include(venta =>
                    venta.Usuario)
                .OrderByDescending(venta =>
                    venta.FechaVenta)
                .ToListAsync();
        }
    }
}