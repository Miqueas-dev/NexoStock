using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexoStock.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public string IdUsuario { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Fecha de Venta")]
        public DateTime FechaVenta { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total")]
        public decimal Total { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; }

        // Propiedades de navegación
        public Cliente? Cliente { get; set; }

        public ApplicationUser? Usuario { get; set; }

        public ICollection<DetalleVenta> Detalles { get; set; }
            = new List<DetalleVenta>();
    }
}