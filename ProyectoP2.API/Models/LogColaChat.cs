using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("log_colas_chat")]
    public class LogColaChat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MensajeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Accion { get; set; } = string.Empty; // ENVIADO_A_COLA, RECIBIDO_DE_COLA, PROCESADO, ERROR

        public string? DetalleEstado { get; set; }

        public string? ContenidoMensaje { get; set; } // Contenido real del mensaje para evidencia

        [Required]
        public DateTime FechaAccion { get; set; }

        // Navegación
        [ForeignKey("MensajeId")]
        public MensajeChat? Mensaje { get; set; }
    }
}
