using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("facturas")]
    public class Factura
    {
        [Key]
        public int Id { get; set; }

        public string NumeroFactura { get; set; } = string.Empty;

        [Required]
        public int ClienteId { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Impuesto { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Required]
        public string Estado { get; set; } = "PENDIENTE"; // PENDIENTE, PAGADA, ANULADA

        public string? Observaciones { get; set; }

        public string? UsuarioCreador { get; set; }

        // Navegación
        [ForeignKey("ClienteId")]
        public virtual Cliente? Cliente { get; set; }

        public virtual ICollection<DetalleFactura>? DetallesFactura { get; set; }
    }
}
