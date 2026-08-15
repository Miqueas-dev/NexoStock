using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Models.ViewModels;

namespace NexoStock.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var modelo = new DashboardViewModel();

            DateTime inicioHoy = DateTime.Today;
            DateTime inicioManana = inicioHoy.AddDays(1);


            /*
             * DATOS GENERALES
             */
            modelo.ClientesActivos = await _context.Clientes
                .CountAsync(cliente =>
                    cliente.Activo);

            modelo.ProductosActivos = await _context.Productos
                .CountAsync(producto =>
                    producto.Activo);

            modelo.ProductosStockBajo = await _context.Productos
                .CountAsync(producto =>
                    producto.Activo &&
                    producto.Stock > 0 &&
                    producto.Stock <= 5);

            modelo.ProductosSinStock = await _context.Productos
                .CountAsync(producto =>
                    producto.Activo &&
                    producto.Stock == 0);

            modelo.CategoriasActivas = await _context.Categorias
                .CountAsync(categoria =>
                    categoria.Activo);


            /*
             * PRODUCTOS CON STOCK BAJO
             *
             * Lo usamos tanto para Administrador
             * como para Almacen.
             */
            if (User.IsInRole("Administrador") ||
                User.IsInRole("Almacen"))
            {
                modelo.ProductosConStockBajo =
                    await _context.Productos
                        .Include(producto =>
                            producto.Categoria)
                        .Where(producto =>
                            producto.Activo &&
                            producto.Stock <= 5)
                        .OrderBy(producto =>
                            producto.Stock)
                        .ThenBy(producto =>
                            producto.Nombre)
                        .Take(5)
                        .ToListAsync();
            }


            /*
             * ADMINISTRADOR
             */
            if (User.IsInRole("Administrador"))
            {
                modelo.VentasHoy = await _context.Ventas
                    .CountAsync(venta =>
                        venta.Estado &&
                        venta.FechaVenta >= inicioHoy &&
                        venta.FechaVenta < inicioManana);


                modelo.TotalVendidoHoy =
                    await _context.Ventas
                        .Where(venta =>
                            venta.Estado &&
                            venta.FechaVenta >= inicioHoy &&
                            venta.FechaVenta < inicioManana)
                        .SumAsync(venta =>
                            (decimal?)venta.Total)
                    ?? 0;


                modelo.UltimasVentas =
                    await _context.Ventas
                        .Include(venta =>
                            venta.Cliente)
                        .Include(venta =>
                            venta.Usuario)
                        .OrderByDescending(venta =>
                            venta.FechaVenta)
                        .Take(5)
                        .ToListAsync();
            }


            /*
             * VENDEDOR
             */
            if (User.IsInRole("Vendedor"))
            {
                var usuario =
                    await _userManager
                        .GetUserAsync(User);

                if (usuario != null)
                {
                    modelo.MisVentasHoy =
                        await _context.Ventas
                            .CountAsync(venta =>
                                venta.Estado &&
                                venta.IdUsuario == usuario.Id &&
                                venta.FechaVenta >= inicioHoy &&
                                venta.FechaVenta < inicioManana);


                    modelo.MiTotalVendidoHoy =
                        await _context.Ventas
                            .Where(venta =>
                                venta.Estado &&
                                venta.IdUsuario == usuario.Id &&
                                venta.FechaVenta >= inicioHoy &&
                                venta.FechaVenta < inicioManana)
                            .SumAsync(venta =>
                                (decimal?)venta.Total)
                        ?? 0;


                    modelo.MisUltimasVentas =
                        await _context.Ventas
                            .Include(venta =>
                                venta.Cliente)
                            .Where(venta =>
                                venta.IdUsuario == usuario.Id)
                            .OrderByDescending(venta =>
                                venta.FechaVenta)
                            .Take(5)
                            .ToListAsync();
                }
            }


            return View(modelo);
        }
    }
}