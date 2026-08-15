using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoStock.Data;
using NexoStock.Models;

namespace NexoStock.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }


        // ============================================================
        // INDEX
        // ============================================================

        public async Task<IActionResult> Index()
        {
            return View(
                await _context.Clientes
                    .OrderBy(cliente => cliente.Nombres)
                    .ToListAsync()
            );
        }


        // ============================================================
        // DETAILS
        // ============================================================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(cliente =>
                    cliente.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }


        // ============================================================
        // CREATE - GET
        // ============================================================

        public IActionResult Create()
        {
            return View();
        }


        // ============================================================
        // CREATE - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind(
                "IdCliente," +
                "TipoDocumento," +
                "NumeroDocumento," +
                "Nombres," +
                "Correo," +
                "Telefono," +
                "Direccion," +
                "Activo"
            )]
            Cliente cliente)
        {
            // Normalizar datos
            cliente.TipoDocumento =
                cliente.TipoDocumento
                    .Trim()
                    .ToUpper();

            cliente.NumeroDocumento =
                cliente.NumeroDocumento
                    .Trim();

            cliente.Nombres =
                cliente.Nombres
                    .Trim();

            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                cliente.Correo =
                    cliente.Correo
                        .Trim()
                        .ToLower();
            }

            if (!string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                cliente.Telefono =
                    cliente.Telefono
                        .Trim();
            }

            if (!string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                cliente.Direccion =
                    cliente.Direccion
                        .Trim();
            }


            // ========================================================
            // VALIDAR DOCUMENTO DUPLICADO
            // ========================================================

            bool documentoDuplicado =
                await _context.Clientes
                    .AnyAsync(clienteRegistrado =>
                        clienteRegistrado.NumeroDocumento
                        == cliente.NumeroDocumento);

            if (documentoDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Cliente.NumeroDocumento),
                    "Ya existe un cliente con este número de documento."
                );
            }


            // ========================================================
            // VALIDAR CORREO DUPLICADO
            // ========================================================

            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                bool correoDuplicado =
                    await _context.Clientes
                        .AnyAsync(clienteRegistrado =>
                            clienteRegistrado.Correo != null &&
                            clienteRegistrado.Correo
                                .ToLower()
                            == cliente.Correo.ToLower());

                if (correoDuplicado)
                {
                    ModelState.AddModelError(
                        nameof(Cliente.Correo),
                        "Ya existe un cliente registrado con este correo."
                    );
                }
            }


            // ========================================================
            // GUARDAR
            // ========================================================

            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    $"¡Cliente {cliente.Nombres} registrado correctamente!";

                return RedirectToAction(
                    nameof(Index)
                );
            }


            return View(cliente);
        }


        // ============================================================
        // EDIT - GET
        // ============================================================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente =
                await _context.Clientes
                    .FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }


        // ============================================================
        // EDIT - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind(
                "IdCliente," +
                "TipoDocumento," +
                "NumeroDocumento," +
                "Nombres," +
                "Correo," +
                "Telefono," +
                "Direccion," +
                "Activo"
            )]
            Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return NotFound();
            }


            // Normalizar datos
            cliente.TipoDocumento =
                cliente.TipoDocumento
                    .Trim()
                    .ToUpper();

            cliente.NumeroDocumento =
                cliente.NumeroDocumento
                    .Trim();

            cliente.Nombres =
                cliente.Nombres
                    .Trim();

            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                cliente.Correo =
                    cliente.Correo
                        .Trim()
                        .ToLower();
            }

            if (!string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                cliente.Telefono =
                    cliente.Telefono
                        .Trim();
            }

            if (!string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                cliente.Direccion =
                    cliente.Direccion
                        .Trim();
            }


            // ========================================================
            // VALIDAR DOCUMENTO DUPLICADO
            // ========================================================

            bool documentoDuplicado =
                await _context.Clientes
                    .AnyAsync(clienteRegistrado =>
                        clienteRegistrado.NumeroDocumento
                        == cliente.NumeroDocumento
                        &&
                        clienteRegistrado.IdCliente
                        != cliente.IdCliente);

            if (documentoDuplicado)
            {
                ModelState.AddModelError(
                    nameof(Cliente.NumeroDocumento),
                    "El número de documento pertenece a otro cliente."
                );
            }


            // ========================================================
            // VALIDAR CORREO DUPLICADO
            // ========================================================

            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                bool correoDuplicado =
                    await _context.Clientes
                        .AnyAsync(clienteRegistrado =>
                            clienteRegistrado.Correo != null
                            &&
                            clienteRegistrado.IdCliente
                            != cliente.IdCliente
                            &&
                            clienteRegistrado.Correo
                                .ToLower()
                            == cliente.Correo.ToLower());

                if (correoDuplicado)
                {
                    ModelState.AddModelError(
                        nameof(Cliente.Correo),
                        "El correo pertenece a otro cliente."
                    );
                }
            }


            // ========================================================
            // ACTUALIZAR
            // ========================================================

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);

                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        $"Cliente {cliente.Nombres} actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(
                        cliente.IdCliente))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(
                    nameof(Index)
                );
            }


            return View(cliente);
        }


        // ============================================================
        // EXISTS
        // ============================================================

        private bool ClienteExists(int id)
        {
            return _context.Clientes
                .Any(cliente =>
                    cliente.IdCliente == id);
        }


        // ============================================================
        // DELETE - GET
        // ============================================================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(cliente =>
                    cliente.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }


        // ============================================================
        // DELETE - POST
        // ============================================================

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            var cliente =
                await _context.Clientes
                    .FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }


            bool tieneVentas =
                await _context.Ventas
                    .AnyAsync(venta =>
                        venta.IdCliente == id);

            if (tieneVentas)
            {
                TempData["Error"] =
                    "No se puede eliminar el cliente porque tiene ventas registradas.";

                return RedirectToAction(
                    nameof(Index)
                );
            }


            _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();


            TempData["Mensaje"] =
                "Cliente eliminado correctamente.";


            return RedirectToAction(
                nameof(Index)
            );
        }
    }
}