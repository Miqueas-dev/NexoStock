using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "El nombre completo es Obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre  no puede superar los 100 caracteres")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;
    }
}
