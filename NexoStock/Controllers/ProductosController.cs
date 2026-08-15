using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Repository;

namespace NexoStock.Controllers
{
    [Authorize(
        Roles = "Administrador,Vendedor,Almacen"
    )]
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ProductoRepository _productoRepository;


        public ProductosController(
            AppDbContext context,
            ProductoRepository productoRepository)
        {
            _context = context;
            _productoRepository = productoRepository;
        }


        // ============================================================
        // INDEX
        // ============================================================

        public async Task<IActionResult> Index()
        {
            var resultado =
                await _productoRepository
                    .ObtenerProductosPaginados(
                        nombre: "",
                        precioMinimo: 0,
                        paginaActual: 1,
                        elementosPorPagina: 5
                    );


            ViewBag.Nombre = "";
            ViewBag.PrecioMinimo = 0;
            ViewBag.PaginaActual = 1;
            ViewBag.ElementosPorPagina = 5;


            ViewBag.TotalPaginas =
                Math.Max(
                    1,
                    (int)Math.Ceiling(
                        (double)resultado.totalRegistros / 5
                    )
                );


            ViewBag.TotalRegistros =
                resultado.totalRegistros;


            return View(
                resultado.productos
            );
        }


        // ============================================================
        // FILTROS + PAGINACIÓN
        // ============================================================

        public async Task<IActionResult> ObtenerProductos(
            string nombre = "",
            decimal precioMinimo = 0,
            int paginaActual = 1,
            int elementosPorPagina = 5)
        {
            nombre ??= "";

            nombre =
                nombre.Trim();


            precioMinimo =
                Math.Max(
                    0,
                    precioMinimo
                );


            paginaActual =
                Math.Max(
                    1,
                    paginaActual
                );


            elementosPorPagina =
                elementosPorPagina <= 0
                    ? 5
                    : elementosPorPagina;


            var resultado =
                await _productoRepository
                    .ObtenerProductosPaginados(
                        nombre,
                        precioMinimo,
                        paginaActual,
                        elementosPorPagina
                    );


            ViewBag.Nombre =
                nombre;

            ViewBag.PrecioMinimo =
                precioMinimo;

            ViewBag.PaginaActual =
                paginaActual;

            ViewBag.ElementosPorPagina =
                elementosPorPagina;


            ViewBag.TotalPaginas =
                Math.Max(
                    1,
                    (int)Math.Ceiling(
                        (double)resultado.totalRegistros
                        / elementosPorPagina
                    )
                );


            ViewBag.TotalRegistros =
                resultado.totalRegistros;


            return View(
                "Index",
                resultado.productos
            );
        }


        // ============================================================
        // DETAILS
        // ============================================================

        public async Task<IActionResult> Details(
            int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var producto =
                await _context.Productos
                    .Include(producto =>
                        producto.Categoria)
                    .FirstOrDefaultAsync(producto =>
                        producto.IdProducto == id);


            if (producto == null)
            {
                return NotFound();
            }


            return View(producto);
        }


        // ============================================================
        // CREATE - GET
        // ============================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await CargarCategoriasAsync();

            return View();
        }


        // ============================================================
        // CREATE - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(
            [Bind(
                "IdProducto," +
                "Nombre," +
                "Descripcion," +
                "Precio," +
                "Stock," +
                "IdCategoria," +
                "Activo"
            )]
            Producto producto)
        {
            // ========================================================
            // NORMALIZAR
            // ========================================================

            producto.Nombre =
                producto.Nombre.Trim();


            if (!string.IsNullOrWhiteSpace(
                producto.Descripcion))
            {
                producto.Descripcion =
                    producto.Descripcion.Trim();
            }


            // ========================================================
            // NOMBRE DUPLICADO
            // ========================================================

            bool nombreDuplicado =
                await _context.Productos
                    .AnyAsync(productoRegistrado =>
                        productoRegistrado.Nombre
                            .ToLower()
                        ==
                        producto.Nombre
                            .ToLower());


            if (nombreDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Producto.Nombre),
                    "Ya existe un producto con este nombre."
                );
            }


            // ========================================================
            // VALIDAR CATEGORÍA
            // ========================================================

            var categoria =
                await _context.Categorias
                    .FirstOrDefaultAsync(categoria =>
                        categoria.IdCategoria
                        == producto.IdCategoria);


            if (categoria == null)
            {
                ModelState.AddModelError(
                    nameof(Producto.IdCategoria),
                    "La categoría seleccionada no existe."
                );
            }
            else if (!categoria.Activo)
            {
                ModelState.AddModelError(
                    nameof(Producto.IdCategoria),
                    "La categoría seleccionada se encuentra inactiva."
                );
            }


            // ========================================================
            // GUARDAR
            // ========================================================

            if (ModelState.IsValid)
            {
                _context.Productos.Add(
                    producto
                );


                await _context
                    .SaveChangesAsync();


                TempData["Mensaje"] =
                    $"¡Producto {producto.Nombre} registrado correctamente!";


                return RedirectToAction(
                    nameof(Index)
                );
            }


            await CargarCategoriasAsync(
                producto.IdCategoria
            );


            return View(producto);
        }


        // ============================================================
        // EDIT - GET
        // ============================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var producto =
                await _context.Productos
                    .FindAsync(id);


            if (producto == null)
            {
                return NotFound();
            }


            await CargarCategoriasAsync(
                producto.IdCategoria
            );


            return View(producto);
        }


        // ============================================================
        // EDIT - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind(
                "IdProducto," +
                "Nombre," +
                "Descripcion," +
                "Precio," +
                "Stock," +
                "IdCategoria," +
                "Activo"
            )]
            Producto producto)
        {
            if (
                id !=
                producto.IdProducto
            )
            {
                return NotFound();
            }


            // ========================================================
            // NORMALIZAR
            // ========================================================

            producto.Nombre =
                producto.Nombre.Trim();


            if (!string.IsNullOrWhiteSpace(
                producto.Descripcion))
            {
                producto.Descripcion =
                    producto.Descripcion.Trim();
            }


            // ========================================================
            // NOMBRE DUPLICADO
            // ========================================================

            bool nombreDuplicado =
                await _context.Productos
                    .AnyAsync(productoRegistrado =>
                        productoRegistrado.IdProducto
                            != producto.IdProducto
                        &&
                        productoRegistrado.Nombre
                            .ToLower()
                        ==
                        producto.Nombre
                            .ToLower());


            if (nombreDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Producto.Nombre),
                    "Ya existe otro producto con este nombre."
                );
            }


            // ========================================================
            // VALIDAR CATEGORÍA
            // ========================================================

            var categoria =
                await _context.Categorias
                    .FirstOrDefaultAsync(categoria =>
                        categoria.IdCategoria
                        == producto.IdCategoria);


            if (categoria == null)
            {
                ModelState.AddModelError(
                    nameof(Producto.IdCategoria),
                    "La categoría seleccionada no existe."
                );
            }
            else if (!categoria.Activo)
            {
                ModelState.AddModelError(
                    nameof(Producto.IdCategoria),
                    "La categoría seleccionada se encuentra inactiva."
                );
            }


            // ========================================================
            // ACTUALIZAR
            // ========================================================

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(
                        producto
                    );


                    await _context
                        .SaveChangesAsync();


                    TempData["Mensaje"] =
                        $"Producto {producto.Nombre} actualizado correctamente.";
                }
                catch (
                    DbUpdateConcurrencyException
                )
                {
                    if (
                        !ProductoExists(
                            producto.IdProducto
                        )
                    )
                    {
                        return NotFound();
                    }


                    throw;
                }


                return RedirectToAction(
                    nameof(Index)
                );
            }


            await CargarCategoriasAsync(
                producto.IdCategoria
            );


            return View(producto);
        }


        // ============================================================
        // DELETE - GET
        // ============================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(
            int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var producto =
                await _context.Productos
                    .Include(producto =>
                        producto.Categoria)
                    .FirstOrDefaultAsync(producto =>
                        producto.IdProducto == id);


            if (producto == null)
            {
                return NotFound();
            }


            return View(producto);
        }


        // ============================================================
        // DELETE - POST
        // ============================================================

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult>
            DeleteConfirmed(int id)
        {
            var producto =
                await _context.Productos
                    .FindAsync(id);


            if (producto == null)
            {
                return NotFound();
            }


            // ========================================================
            // VALIDAR HISTORIAL DE VENTAS
            // ========================================================

            bool tieneVentas =
                await _context.DetallesVenta
                    .AnyAsync(detalle =>
                        detalle.IdProducto == id);


            if (tieneVentas)
            {
                TempData["Error"] =
                    "No se puede eliminar el producto porque forma parte del historial de ventas. Puede desactivarlo en lugar de eliminarlo.";


                return RedirectToAction(
                    nameof(Index)
                );
            }


            // ========================================================
            // ELIMINAR
            // ========================================================

            _context.Productos.Remove(
                producto
            );


            await _context
                .SaveChangesAsync();


            TempData["Mensaje"] =
                $"Producto {producto.Nombre} eliminado correctamente.";


            return RedirectToAction(
                nameof(Index)
            );
        }


        // ============================================================
        // CARGAR CATEGORÍAS ACTIVAS
        // ============================================================

        private async Task CargarCategoriasAsync(
            int? categoriaSeleccionada = null)
        {
            var categorias =
                await _context.Categorias
                    .Where(categoria =>
                        categoria.Activo)
                    .OrderBy(categoria =>
                        categoria.Nombre)
                    .ToListAsync();


            ViewData["IdCategoria"] =
                new SelectList(
                    categorias,
                    "IdCategoria",
                    "Nombre",
                    categoriaSeleccionada
                );
        }


        // ============================================================
        // EXISTS
        // ============================================================

        private bool ProductoExists(
            int id)
        {
            return _context.Productos
                .Any(producto =>
                    producto.IdProducto == id);
        }
    }
}