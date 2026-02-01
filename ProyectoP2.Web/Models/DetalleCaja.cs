using System.ComponentModel.DataAnnotations;

namespace ProyectoP2.Web.Models
{
    public class DetalleCaja
    {
        public int Id { get; set; }

        public int CajaDiariaId { get; set; }

        public int? FacturaId { get; set; }

        [Required]
        [Display(Name = "Tipo")]
        public string TipoMovimiento { get; set; }

        [Required(ErrorMessage = "Seleccione un método de pago")]
        [Display(Name = "Método de Pago")]
        public int MetodoPagoId { get; set; }

        public int? CuentaBancariaId { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        [Display(Name = "Concepto")]
        public string? Concepto { get; set; }

        public DateTime FechaRegistro { get; set; }

        public CajaDiaria? CajaDiaria { get; set; }
        public Factura? Factura { get; set; }
        public MetodoPago? MetodoPago { get; set; }
        public CuentaBancaria? CuentaBancaria { get; set; }
    }
}
