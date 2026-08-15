using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models
{
    public class Cliente : IValidatableObject
    {
        [Key]
        public int IdCliente { get; set; }


        [Display(Name = "Tipo de documento")]
        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [StringLength(
            3,
            ErrorMessage = "El tipo de documento no puede superar los 3 caracteres."
        )]
        [RegularExpression(
            "^(DNI|RUC)$",
            ErrorMessage = "Seleccione DNI o RUC."
        )]
        public string TipoDocumento { get; set; } = string.Empty;


        [Display(Name = "Número de documento")]
        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(
            11,
            ErrorMessage = "El documento no puede superar los 11 caracteres."
        )]
        [RegularExpression(
            @"^\d+$",
            ErrorMessage = "El documento solo debe contener números."
        )]
        public string NumeroDocumento { get; set; } = string.Empty;


        [Display(Name = "Nombres y apellidos")]
        [Required(
    ErrorMessage = "El nombre del cliente es obligatorio."
)]
        [StringLength(
    120,
    MinimumLength = 3,
    ErrorMessage = "El nombre debe contener entre 3 y 120 caracteres."
)]
        [RegularExpression(
    @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$",
    ErrorMessage = "El nombre solo puede contener letras y espacios."
)]
        public string Nombres { get; set; } = string.Empty;


        [EmailAddress(
            ErrorMessage = "Ingrese un correo válido."
        )]
        [StringLength(
            150,
            ErrorMessage = "El correo no puede superar los 150 caracteres."
        )]
        public string? Correo { get; set; }


        [Display(Name = "Teléfono")]
        [StringLength(
            9,
            ErrorMessage = "El teléfono no puede superar los 9 caracteres."
        ), RegularExpression(
    @"^9\d{8}$",
    ErrorMessage = "El teléfono debe contener 9 dígitos y comenzar con 9."
)]
        public string? Telefono { get; set; }


        [Display(Name = "Dirección")]
        [StringLength(
            200,
            ErrorMessage = "La dirección no puede superar los 200 caracteres."
        )]
        public string? Direccion { get; set; }


        public bool Activo { get; set; } = true;


        // ============================================================
        // VALIDACIÓN CRUZADA DNI / RUC
        // ============================================================

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (
                string.IsNullOrWhiteSpace(TipoDocumento) ||
                string.IsNullOrWhiteSpace(NumeroDocumento)
            )
            {
                yield break;
            }


            if (
                TipoDocumento == "DNI" &&
                NumeroDocumento.Length != 8
            )
            {
                yield return new ValidationResult(
                    "El DNI debe contener exactamente 8 dígitos.",
                    new[]
                    {
                        nameof(NumeroDocumento)
                    }
                );
            }


            if (
                TipoDocumento == "RUC" &&
                NumeroDocumento.Length != 11
            )
            {
                yield return new ValidationResult(
                    "El RUC debe contener exactamente 11 dígitos.",
                    new[]
                    {
                        nameof(NumeroDocumento)
                    }
                );
            }
        }
    }
}