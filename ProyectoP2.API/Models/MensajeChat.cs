using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("mensajes_chat")]
    public class MensajeChat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Emisor { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TipoEmisor { get; set; } = string.Empty; // CLIENTE, EMPLEADO

        [Required]
        public string Mensaje { get; set; } = string.Empty;

        [Required]
        public DateTime FechaEnvio { get; set; }

        [Required]
        public bool Leido { get; set; } = false;

        [Required]
        [MaxLength(20)]
        public string EstadoEnCola { get; set; } = "PENDIENTE"; // PENDIENTE, EN_COLA, PROCESADO

        public DateTime? FechaProcesado { get; set; }

        // Navegación
        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }
    }
}
