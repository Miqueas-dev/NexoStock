using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Repository;

namespace NexoStock.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor,Almacen")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosApiController : ControllerBase
    {
        private readonly ProductoRepository _productoRepository;
        private readonly AppDbContext _context;


        public ProductosApiController(
            ProductoRepository productoRepository,
            AppDbContext context)
        {
            _productoRepository =
                productoRepository;

            _context =
                context;
        }


        // ============================================================
        // GET TODOS
        // ============================================================

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var productos =
                await _productoRepository
                    .ObtenerProductos();


            return Ok(productos);
        }


        // ============================================================
        // GET PAGINADO
        // ============================================================

        [HttpGet("paginado")]
        public async Task<ActionResult> GetPaginado(
            [FromQuery] string? nombre,
            [FromQuery] decimal precioMinimo,
            [FromQuery] int paginaActual,
            [FromQuery] int elementosPorPagina)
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


            var (productos, total) =
                await _productoRepository
                    .ObtenerProductosPaginados(
                        nombre,
                        precioMinimo,
                        paginaActual,
                        elementosPorPagina
                    );


            return Ok(
                new
                {
                    data = productos,
                    total
                }
            );
        }


        // ============================================================
        // GET POR ID
        // ============================================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetPorId(
            int id)
        {
            var producto =
                await _productoRepository
                    .ObtenerProductoPorId(id);


            if (producto == null)
            {
                return NotFound();
            }


            return Ok(producto);
        }


        // ============================================================
        // CREATE
        // ============================================================

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> Create(
            [FromBody] Producto producto)
        {
            producto.Nombre =
                producto.Nombre.Trim();


            if (!string.IsNullOrWhiteSpace(
                producto.Descripcion))
            {
                producto.Descripcion =
                    producto.Descripcion.Trim();
            }


            if (!ModelState.IsValid)
            {
                return BadRequest(
                    ModelState
                );
            }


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
                return Conflict(
                    new
                    {
                        mensaje =
                            "Ya existe un producto con este nombre."
                    }
                );
            }


            var categoria =
                await _context.Categorias
                    .FirstOrDefaultAsync(categoria =>
                        categoria.IdCategoria
                        == producto.IdCategoria);


            if (categoria == null)
            {
                return BadRequest(
                    new
                    {
                        mensaje =
                            "La categoría seleccionada no existe."
                    }
                );
            }


            if (!categoria.Activo)
            {
                return BadRequest(
                    new
                    {
                        mensaje =
                            "La categoría seleccionada se encuentra inactiva."
                    }
                );
            }


            var id =
                await _productoRepository
                    .AgregarProducto(
                        producto
                    );


            return CreatedAtAction(
                nameof(GetPorId),
                new
                {
                    id
                },
                producto
            );
        }


        // ============================================================
        // UPDATE
        // ============================================================

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> Update(
            int id,
            [FromBody] Producto producto)
        {
            var existe =
                await _productoRepository
                    .ObtenerProductoPorId(id);


            if (existe == null)
            {
                return NotFound();
            }


            producto.IdProducto =
                id;


            producto.Nombre =
                producto.Nombre.Trim();


            if (!string.IsNullOrWhiteSpace(
                producto.Descripcion))
            {
                producto.Descripcion =
                    producto.Descripcion.Trim();
            }


            if (!ModelState.IsValid)
            {
                return BadRequest(
                    ModelState
                );
            }


            bool nombreDuplicado =
                await _context.Productos
                    .AnyAsync(productoRegistrado =>
                        productoRegistrado.IdProducto
                            != id
                        &&
                        productoRegistrado.Nombre
                            .ToLower()
                        ==
                        producto.Nombre
                            .ToLower());


            if (nombreDuplicado)
            {
                return Conflict(
                    new
                    {
                        mensaje =
                            "Ya existe otro producto con este nombre."
                    }
                );
            }


            var categoria =
                await _context.Categorias
                    .FirstOrDefaultAsync(categoria =>
                        categoria.IdCategoria
                        == producto.IdCategoria);


            if (categoria == null)
            {
                return BadRequest(
                    new
                    {
                        mensaje =
                            "La categoría seleccionada no existe."
                    }
                );
            }


            if (!categoria.Activo)
            {
                return BadRequest(
                    new
                    {
                        mensaje =
                            "La categoría seleccionada se encuentra inactiva."
                    }
                );
            }


            await _productoRepository
                .ActualizarProductoAsync(
                    producto
                );


            return NoContent();
        }


        // ============================================================
        // DELETE
        // ============================================================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> Delete(
            int id)
        {
            var existe =
                await _productoRepository
                    .ObtenerProductoPorId(id);


            if (existe == null)
            {
                return NotFound();
            }


            bool tieneVentas =
                await _context.DetallesVenta
                    .AnyAsync(detalle =>
                        detalle.IdProducto == id);


            if (tieneVentas)
            {
                return Conflict(
                    new
                    {
                        mensaje =
                            "No se puede eliminar el producto porque forma parte del historial de ventas."
                    }
                );
            }


            await _productoRepository
                .EliminarProductoAsync(id);


            return NoContent();
        }
    }
}