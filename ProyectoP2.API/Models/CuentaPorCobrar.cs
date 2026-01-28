using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("cuentas_por_cobrar")]
    public class CuentaPorCobrar
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FacturaId { get; set; }

        [Required]
        public int ClienteId { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public DateTime? FechaVencimiento { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoPagado { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoPendiente { get; set; }

        [Required]
        public string Estado { get; set; } = "PENDIENTE"; // PENDIENTE, PAGADA, VENCIDA

        // Navegación
        [ForeignKey("FacturaId")]
        public virtual Factura? Factura { get; set; }

        [ForeignKey("ClienteId")]
        public virtual Cliente? Cliente { get; set; }

        public virtual ICollection<Pago>? Pagos { get; set; }
    }
}
