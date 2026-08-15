using System.ComponentModel.DataAnnotations;

namespace NexoStock.Models
{
    public class MensajeChat
    {
        [Key]
        public int IdMensajeChat { get; set; }

        [Required]
        [StringLength(256)]
        public string Remitente { get; set; } = string.Empty;

        [StringLength(256)]
        public string? Destinatario { get; set; }

        [Required]
        [StringLength(50)]
        public string RolRemitente { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Contenido { get; set; } = string.Empty;

        public DateTime FechaEnvio { get; set; }

        public bool EsGlobal { get; set; }
    }
}