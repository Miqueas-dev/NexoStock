using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using NexoStock.Data;
using NexoStock.Models;
using NexoStock.Models.ViewModels;
using NexoStock.Repository;

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NexoStock.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly VentaRepository _ventaRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public VentasController(
        VentaRepository ventaRepository,
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        IWebHostEnvironment environment)
        {
            _ventaRepository = ventaRepository;
            _userManager = userManager;
            _context = context;
            _environment = environment;
        }


        // ============================================================
        // DESCARGAR PDF
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> DescargarPdf(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.IdVenta == id);

            if (venta == null)
            {
                return NotFound();
            }


            // ============================================================
            // LOGO NEXOSTOCK
            // ============================================================

            var rutaLogo = Path.Combine(
                _environment.WebRootPath,
                "images",
                "branding",
                "nexostock-logo-pdf-64x64.png"
            );


            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);

                    page.Margin(35);

                    page.DefaultTextStyle(x =>
                        x.FontSize(10)
                         .FontColor("#172033"));


                    // =====================================================
                    // HEADER
                    // =====================================================

                    page.Header()
                        .Background("#0B1220")
                        .Padding(20)
                        .Row(row =>
                        {
                            // =============================================
                            // LOGO + MARCA
                            // =============================================

                            row.RelativeItem()
                                .Row(brand =>
                                {
                                    brand.ConstantItem(46)
                                        .Height(46)
                                        .Image(rutaLogo);


                                    brand.RelativeItem()
                                        .PaddingLeft(12)
                                        .Column(column =>
                                        {
                                            column.Item()
                                                .Text("NexoStock")
                                                .FontSize(20)
                                                .Bold()
                                                .FontColor(Colors.White);


                                            column.Item()
                                                .Text("Gestión comercial")
                                                .FontSize(9)
                                                .FontColor("#AAB4C3");
                                        });
                                });


                            // =============================================
                            // INFORMACIÓN DE LA VENTA
                            // =============================================

                            row.RelativeItem()
                                .AlignRight()
                                .Column(column =>
                                {
                                    column.Item()
                                        .AlignRight()
                                        .Text(
                                            $"Detalle de Venta #{venta.IdVenta}")
                                        .FontSize(15)
                                        .SemiBold()
                                        .FontColor(Colors.White);


                                    column.Item()
                                        .AlignRight()
                                        .PaddingTop(4)
                                        .Text(
                                            venta.FechaVenta
                                                .ToString(
                                                    "dd/MM/yyyy HH:mm"))
                                        .FontSize(9)
                                        .FontColor("#CBD5E1");


                                    column.Item()
                                        .AlignRight()
                                        .PaddingTop(5)
                                        .Text(
                                            venta.Estado
                                                ? "ACTIVA"
                                                : "ANULADA")
                                        .FontSize(9)
                                        .Bold()
                                        .FontColor(
                                            venta.Estado
                                                ? "#34D399"
                                                : "#F87171");
                                });
                        });


                    // =====================================================
                    // CONTENIDO
                    // =====================================================

                    page.Content()
                        .PaddingTop(24)
                        .Column(column =>
                        {
                            column.Spacing(20);


                            // =============================================
                            // INFORMACIÓN GENERAL
                            // =============================================

                            column.Item()
                                .Background("#F4F7FB")
                                .Border(1)
                                .BorderColor("#D9E0EA")
                                .Padding(16)
                                .Column(info =>
                                {
                                    info.Item()
                                        .Text("Información de la venta")
                                        .FontSize(12)
                                        .Bold()
                                        .FontColor("#5B5CF0");


                                    info.Item()
                                        .PaddingTop(12)
                                        .Row(row =>
                                        {
                                            // CLIENTE
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("Cliente")
                                                        .FontSize(9)
                                                        .FontColor(
                                                            "#718096");


                                                    c.Item()
                                                        .PaddingTop(3)
                                                        .Text(
                                                            venta.Cliente
                                                                ?.Nombres
                                                            ?? "Sin cliente")
                                                        .Bold();
                                                });


                                            // VENDEDOR
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("Vendedor")
                                                        .FontSize(9)
                                                        .FontColor(
                                                            "#718096");


                                                    c.Item()
                                                        .PaddingTop(3)
                                                        .Text(
                                                            venta.Usuario
                                                                ?.NombreCompleto
                                                            ?? "No disponible")
                                                        .Bold();
                                                });
                                        });


                                    info.Item()
                                        .PaddingTop(14)
                                        .Row(row =>
                                        {
                                            // FECHA
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("Fecha de venta")
                                                        .FontSize(9)
                                                        .FontColor(
                                                            "#718096");


                                                    c.Item()
                                                        .PaddingTop(3)
                                                        .Text(
                                                            venta.FechaVenta
                                                                .ToString(
                                                                    "dd/MM/yyyy HH:mm"))
                                                        .Bold();
                                                });


                                            // ESTADO
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("Estado")
                                                        .FontSize(9)
                                                        .FontColor(
                                                            "#718096");


                                                    c.Item()
                                                        .PaddingTop(3)
                                                        .Text(
                                                            venta.Estado
                                                                ? "Activa"
                                                                : "Anulada")
                                                        .Bold()
                                                        .FontColor(
                                                            venta.Estado
                                                                ? "#15875F"
                                                                : "#DC3545");
                                                });
                                        });
                                });


                            // =============================================
                            // TÍTULO DE TABLA
                            // =============================================

                            column.Item()
                                .Text("Productos vendidos")
                                .FontSize(13)
                                .Bold()
                                .FontColor("#172033");


                            // =============================================
                            // TABLA
                            // =============================================

                            column.Item()
                                .Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1.5f);
                                        columns.RelativeColumn(2);
                                    });


                                    table.Header(header =>
                                    {
                                        header.Cell()
                                            .Background("#5B5CF0")
                                            .Padding(9)
                                            .Text("Producto")
                                            .Bold()
                                            .FontColor(Colors.White);


                                        header.Cell()
                                            .Background("#5B5CF0")
                                            .Padding(9)
                                            .AlignRight()
                                            .Text("Precio")
                                            .Bold()
                                            .FontColor(Colors.White);


                                        header.Cell()
                                            .Background("#5B5CF0")
                                            .Padding(9)
                                            .AlignCenter()
                                            .Text("Cantidad")
                                            .Bold()
                                            .FontColor(Colors.White);


                                        header.Cell()
                                            .Background("#5B5CF0")
                                            .Padding(9)
                                            .AlignRight()
                                            .Text("Subtotal")
                                            .Bold()
                                            .FontColor(Colors.White);
                                    });


                                    foreach (var detalle in venta.Detalles)
                                    {
                                        var subtotal =
                                            detalle.PrecioUnitario
                                            * detalle.Cantidad;


                                        table.Cell()
                                            .BorderBottom(1)
                                            .BorderColor("#E3E8EF")
                                            .Padding(9)
                                            .Text(
                                                detalle.Producto
                                                    ?.Nombre
                                                ?? "Producto");


                                        table.Cell()
                                            .BorderBottom(1)
                                            .BorderColor("#E3E8EF")
                                            .Padding(9)
                                            .AlignRight()
                                            .Text(
                                                $"S/ {detalle.PrecioUnitario:N2}");


                                        table.Cell()
                                            .BorderBottom(1)
                                            .BorderColor("#E3E8EF")
                                            .Padding(9)
                                            .AlignCenter()
                                            .Text(
                                                detalle.Cantidad
                                                    .ToString());


                                        table.Cell()
                                            .BorderBottom(1)
                                            .BorderColor("#E3E8EF")
                                            .Padding(9)
                                            .AlignRight()
                                            .Text(
                                                $"S/ {subtotal:N2}")
                                            .Bold();
                                    }
                                });


                            // =============================================
                            // TOTAL
                            // =============================================

                            column.Item()
                                .AlignRight()
                                .Width(230)
                                .Background("#EEF2FF")
                                .Border(1)
                                .BorderColor("#C7D2FE")
                                .Padding(16)
                                .Column(total =>
                                {
                                    total.Item()
                                        .Text("TOTAL DE LA VENTA")
                                        .FontSize(9)
                                        .Bold()
                                        .FontColor("#5B5CF0");


                                    total.Item()
                                        .PaddingTop(5)
                                        .Text(
                                            $"S/ {venta.Total:N2}")
                                        .FontSize(22)
                                        .Bold()
                                        .FontColor("#172033");
                                });


                            // =============================================
                            // MENSAJE FINAL
                            // =============================================

                            column.Item()
                                .PaddingTop(10)
                                .AlignCenter()
                                .Text(
                                    "Gracias por utilizar NexoStock")
                                .FontSize(9)
                                .FontColor("#718096");
                        });


                    // =====================================================
                    // FOOTER
                    // =====================================================

                    page.Footer()
                        .BorderTop(1)
                        .BorderColor("#E3E8EF")
                        .PaddingTop(10)
                        .Row(row =>
                        {
                            row.RelativeItem()
                                .Text("NexoStock")
                                .FontSize(9)
                                .Bold()
                                .FontColor("#5B5CF0");


                            row.RelativeItem()
                                .AlignCenter()
                                .Text(text =>
                                {
                                    text.DefaultTextStyle(style =>
                                        style
                                            .FontSize(8)
                                            .FontColor("#718096"));

                                    text.Span("Página ");

                                    text.CurrentPageNumber();

                                    text.Span(" de ");

                                    text.TotalPages();
                                });


                            row.RelativeItem()
                                .AlignRight()
                                .Text(
                                    "Documento generado por el sistema")
                                .FontSize(8)
                                .FontColor("#718096");
                        });
                });
            });


            // ============================================================
            // GENERAR PDF
            // ============================================================

            byte[] pdf =
                documento.GeneratePdf();


            return File(
                pdf,
                "application/pdf",
                $"Venta_{venta.IdVenta}.pdf");
        }


        // ============================================================
        // REGISTRAR VENTA - GET
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Registrar()
        {
            ViewBag.Clientes = await _context.Clientes
                .Where(cliente =>
                    cliente.Activo)
                .OrderBy(cliente =>
                    cliente.Nombres)
                .ToListAsync();


            ViewBag.Productos = await _context.Productos
                .Where(producto =>
                    producto.Activo &&
                    producto.Stock > 0)
                .OrderBy(producto =>
                    producto.Nombre)
                .ToListAsync();


            var modelo =
                new RegistrarVentaViewModel();


            return View(modelo);
        }


        // ============================================================
        // REGISTRAR VENTA - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            RegistrarVentaViewModel modelo)
        {
            // ========================================================
            // VALIDAR QUE EXISTA AL MENOS UN PRODUCTO
            // ========================================================

            if (
                modelo.Detalles == null ||
                !modelo.Detalles.Any()
            )
            {
                ModelState.AddModelError(
                    "",
                    "Debe agregar al menos un producto a la venta."
                );
            }


            // ========================================================
            // VALIDACIONES DEL MODELO
            // ========================================================

            if (!ModelState.IsValid)
            {
                ViewBag.Clientes =
                    await _context.Clientes
                        .Where(cliente =>
                            cliente.Activo)
                        .OrderBy(cliente =>
                            cliente.Nombres)
                        .ToListAsync();


                ViewBag.Productos =
                    await _context.Productos
                        .Where(producto =>
                            producto.Activo &&
                            producto.Stock > 0)
                        .OrderBy(producto =>
                            producto.Nombre)
                        .ToListAsync();


                return View(modelo);
            }


            // ========================================================
            // OBTENER USUARIO AUTENTICADO
            // ========================================================

            var usuario =
                await _userManager
                    .GetUserAsync(User);


            if (usuario == null)
            {
                return Unauthorized();
            }


            // ========================================================
            // REGISTRAR VENTA
            // ========================================================

            var resultado =
                await _ventaRepository
                    .RegistrarVentaAsync(
                        modelo,
                        usuario.Id
                    );


            // ========================================================
            // ERROR
            // ========================================================

            if (!resultado.Exito)
            {
                TempData["Error"] =
                    resultado.Mensaje;

                return RedirectToAction(
                    nameof(Registrar)
                );
            }


            // ========================================================
            // ÉXITO
            // ========================================================

            TempData["Mensaje"] =
                resultado.Mensaje;


            return RedirectToAction(
                nameof(Registrar)
            );
        }


        // ============================================================
        // LISTADO
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Listado()
        {
            var ventas =
                await _ventaRepository
                    .ListarVentasAsync();


            return View(ventas);
        }


        // ============================================================
        // DETALLE
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var venta = await _context.Ventas
                .Include(v =>
                    v.Cliente)
                .Include(v =>
                    v.Usuario)
                .Include(v =>
                    v.Detalles)
                    .ThenInclude(d =>
                        d.Producto)
                .FirstOrDefaultAsync(v =>
                    v.IdVenta == id);


            if (venta == null)
            {
                return NotFound();
            }


            return View(venta);
        }
    }
}