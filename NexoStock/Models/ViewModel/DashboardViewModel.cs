using NexoStock.Models;

namespace NexoStock.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int VentasHoy { get; set; }

        public decimal TotalVendidoHoy { get; set; }

        public int ClientesActivos { get; set; }

        public int ProductosActivos { get; set; }

        public int ProductosStockBajo { get; set; }

        public int ProductosSinStock { get; set; }

        public int CategoriasActivas { get; set; }

        public int MisVentasHoy { get; set; }

        public decimal MiTotalVendidoHoy { get; set; }

        public List<Venta> UltimasVentas { get; set; }
            = new();

        public List<Venta> MisUltimasVentas { get; set; }
            = new();

        public List<Producto> ProductosConStockBajo { get; set; }
            = new();
    }
}