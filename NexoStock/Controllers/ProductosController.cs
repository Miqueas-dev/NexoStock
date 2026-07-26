using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NexoStock.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ProductoRepository _productoRepository;

        public ProductosController(AppDbContext context, ProductoRepository productoRepository)
        {
            _context = context;
            _productoRepository = productoRepository;
        }

        // GET: Productoes
        public async Task<IActionResult> Index()
        {
            var resultado = await _productoRepository
                .ObtenerProductosPaginados(
                    nombre: "",
                    precioMinimo: 0,
                    paginaActual: 1,
                    elementosPorPagina: 5);

            ViewBag.Nombre = "";
            ViewBag.PrecioMinimo = 0;
            ViewBag.PaginaActual = 1;
            ViewBag.ElementosPorPagina = 5;

            ViewBag.TotalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)resultado.totalRegistros / 5));

            ViewBag.TotalRegistros = resultado.totalRegistros;

            return View(resultado.productos);
        }

        public async Task<IActionResult> ObtenerProductos(
    string nombre = "",
    decimal precioMinimo = 0,
    int paginaActual = 1,
    int elementosPorPagina = 5)
        {
            nombre ??= "";
            precioMinimo = Math.Max(0, precioMinimo);
            paginaActual = Math.Max(1, paginaActual);
            elementosPorPagina = elementosPorPagina <= 0
                ? 5
                : elementosPorPagina;

            var resultado = await _productoRepository
                .ObtenerProductosPaginados(
                    nombre,
                    precioMinimo,
                    paginaActual,
                    elementosPorPagina);

            ViewBag.Nombre = nombre;
            ViewBag.PrecioMinimo = precioMinimo;
            ViewBag.PaginaActual = paginaActual;
            ViewBag.ElementosPorPagina = elementosPorPagina;

            ViewBag.TotalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)resultado.totalRegistros /
                    elementosPorPagina));

            ViewBag.TotalRegistros = resultado.totalRegistros;

            return View("Index", resultado.productos);
        }

        // GET: Productoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.IdProducto == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: Productoes/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "Nombre");
            return View();
        }

        // POST: Productoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([Bind("IdProducto,Nombre,Descripcion,Precio,Stock,IdCategoria,Activo")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] =
                $"¡Producto {producto.Nombre} registrado correctamente!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "Nombre", producto.IdCategoria);
            return View(producto);
        }

        // GET: Productoes/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "Nombre", producto.IdCategoria);
            return View(producto);
        }

        // POST: Productoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, [Bind("IdProducto,Nombre,Descripcion,Precio,Stock,IdCategoria,Activo")] Producto producto)
        {
            if (id != producto.IdProducto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(producto.IdProducto))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "Nombre", producto.IdCategoria);
            return View(producto);
        }

        // GET: Productoes/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.IdProducto == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Productoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.IdProducto == id);
        }
    }
}
