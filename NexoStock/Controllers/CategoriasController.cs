using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexoStock.Data;
using NexoStock.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NexoStock.Controllers
{
    [Authorize(Roles = "Administrador,Almacen")]
    public class CategoriasController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Categorias
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categorias.ToListAsync());
        }

        // GET: Categorias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(m => m.IdCategoria == id);
            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // GET: Categorias/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categorias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCategoria,Nombre,Descripcion,Activo")] Categoria categoria)
        {

            var nombreDuplicado = await _context.Categorias
            .AnyAsync(categoriaRegistrada =>
            categoriaRegistrada.Nombre == categoria.Nombre);

            if (nombreDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Categoria.Nombre),
                    "Ya existe una categoría con este nombre.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(categoria);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] =
                $"¡Categoría {categoria.Nombre} registrada correctamente!";
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // GET: Categorias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: Categorias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCategoria,Nombre,Descripcion,Activo")] Categoria categoria)
        {
            if (id != categoria.IdCategoria)
            {
                return NotFound();
            }

            var nombreDuplicado = await _context.Categorias
            .AnyAsync(categoriaRegistrada =>
            categoriaRegistrada.Nombre == categoria.Nombre
            && categoriaRegistrada.IdCategoria != categoria.IdCategoria);

            if (nombreDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Categoria.Nombre),
                    "Ya existe otra categoría con este nombre.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaExists(categoria.IdCategoria))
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
            return View(categoria);
        }

        // GET: Categorias/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(m => m.IdCategoria == id);
            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias
                .FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            bool tieneProductos = await _context.Productos
                .AnyAsync(producto =>
                    producto.IdCategoria == id);

            if (tieneProductos)
            {
                TempData["Error"] =
                    "No se puede eliminar la categoría porque tiene productos asociados.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categorias.Remove(categoria);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Categoría eliminada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private bool CategoriaExists(int id)
        {
            return _context.Categorias
                .Any(categoria =>
                    categoria.IdCategoria == id);
        }
    }
}
