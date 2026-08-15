using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexoStock.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }


        [Display(Name = "Nombre")]
        [Required(
            ErrorMessage = "El nombre del producto es obligatorio."
        )]
        [StringLength(
            120,
            MinimumLength = 2,
            ErrorMessage = "El nombre debe contener entre 2 y 120 caracteres."
        )]
        public string Nombre { get; set; } = string.Empty;


        [Display(Name = "Descripción")]
        [StringLength(
            300,
            ErrorMessage = "La descripción no puede superar los 300 caracteres."
        )]
        public string? Descripcion { get; set; }


        [Display(Name = "Precio")]
        [Required(
            ErrorMessage = "El precio es obligatorio."
        )]
        [Range(
            0.01,
            999999.99,
            ErrorMessage = "El precio debe ser mayor que cero."
        )]
        public decimal Precio { get; set; }


        [Display(Name = "Stock")]
        [Required(
            ErrorMessage = "El stock es obligatorio."
        )]
        [Range(
            0,
            int.MaxValue,
            ErrorMessage = "El stock no puede ser negativo."
        )]
        public int Stock { get; set; }


        [Display(Name = "Categoría")]
        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Debe seleccionar una categoría."
        )]
        [ForeignKey(nameof(Categoria))]
        public int IdCategoria { get; set; }


        [ValidateNever]
        public Categoria Categoria { get; set; } = null!;


        public bool Activo { get; set; } = true;
    }
}