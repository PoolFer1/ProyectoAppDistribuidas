using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.Web.Models
{
    [Table("pagos")]
    public class Pago
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CuentaPorCobrarId { get; set; }

        [Required]
        public int MetodoPagoId { get; set; }

        public int? CuentaBancariaId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoPagado { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;

        public string? NumeroTransaccion { get; set; }

        public string? Observaciones { get; set; }

        public string? UsuarioRegistro { get; set; }

        // Navegación
        [ForeignKey("CuentaPorCobrarId")]
        public virtual CuentaPorCobrar? CuentaPorCobrar { get; set; }

        [ForeignKey("MetodoPagoId")]
        public virtual MetodoPago? MetodoPago { get; set; }

        [ForeignKey("CuentaBancariaId")]
        public virtual CuentaBancaria? CuentaBancaria { get; set; }
    }
}
