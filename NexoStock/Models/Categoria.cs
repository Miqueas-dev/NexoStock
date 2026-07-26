using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models
{
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoria es Obligatorio")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name ="Descripcion")]
        [StringLength(250, ErrorMessage ="La descripcion no puede superar los 250 caracteres")]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;
    }
}
