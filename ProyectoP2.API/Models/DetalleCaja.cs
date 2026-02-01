using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoP2.API.Models
{
    [Table("detalle_caja")]
    public class DetalleCaja
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CajaDiariaId { get; set; }

        public int? FacturaId { get; set; }

        [Required]
        public string TipoMovimiento { get; set; } // VENTA, GASTO, AJUSTE

        [Required]
        public int MetodoPagoId { get; set; }

        public int? CuentaBancariaId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public string? Concepto { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("CajaDiariaId")]
        public virtual CajaDiaria? CajaDiaria { get; set; }

        [ForeignKey("FacturaId")]
        public virtual Factura? Factura { get; set; }

        [ForeignKey("MetodoPagoId")]
        public virtual MetodoPago? MetodoPago { get; set; }

        [ForeignKey("CuentaBancariaId")]
        public virtual CuentaBancaria? CuentaBancaria { get; set; }
    }
}
