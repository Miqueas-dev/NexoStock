using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Display(Name = "Tipo de documento")]
        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [StringLength(3, ErrorMessage = "El tipo de documento no puede superar los 3 caracteres.")]
        [RegularExpression("^(DNI|RUC)$", ErrorMessage = "Seleccione DNI o RUC.")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Display(Name = "Número de documento")]
        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(11, ErrorMessage = "El documento no puede superar los 11 caracteres.")]
        [RegularExpression(@"^\d{8}$|^\d{11}$",
            ErrorMessage = "El documento debe contener 8 dígitos para DNI u 11 para RUC.")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
        public string Nombres { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
        public string? Correo { get; set; }

        [Display(Name = "Teléfono")]
        [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
        [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
        public string? Telefono { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
        public string? Direccion { get; set; }

        public bool Activo { get; set; } = true;
    }
}