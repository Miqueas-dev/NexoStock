using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models.ViewModels
{
    public class RegistrarVentaViewModel
    {
        [Required(ErrorMessage = "Seleccione un cliente.")]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        public List<DetalleVentaViewModel> Detalles { get; set; }
            = new List<DetalleVentaViewModel>();

        public decimal Total { get; set; }
    }

    public class DetalleVentaViewModel
    {
        public int IdProducto { get; set; }

        public string NombreProducto { get; set; }
            = string.Empty;

        public decimal PrecioUnitario { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        public decimal Subtotal =>
            PrecioUnitario * Cantidad;
    }
}