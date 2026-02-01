using System.ComponentModel.DataAnnotations;

namespace ProyectoP2.Web.Models
{
    public class CajaDiaria
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El responsable es requerido")]
        [Display(Name = "Responsable")]
        public string UsuarioResponsable { get; set; }

        [Required(ErrorMessage = "Seleccione una cuenta bancaria")]
        [Display(Name = "Cuenta Bancaria")]
        public int CuentaBancariaOrigenId { get; set; }

        [Display(Name = "Monto de Apertura")]
        public decimal MontoApertura { get; set; } = 0;

        [Display(Name = "Total Efectivo")]
        public decimal TotalEfectivo { get; set; } = 0;

        [Display(Name = "Total Tarjeta")]
        public decimal TotalTarjeta { get; set; } = 0;

        [Display(Name = "Total Transferencia")]
        public decimal TotalTransferencia { get; set; } = 0;

        [Display(Name = "Total General")]
        public decimal TotalGeneral { get; set; } = 0;

        public string Estado { get; set; } = "ABIERTA";

        [Display(Name = "Fecha Apertura")]
        public DateTime FechaApertura { get; set; }

        [Display(Name = "Fecha Cierre")]
        public DateTime? FechaCierre { get; set; }

        [Display(Name = "Monto Depositado")]
        public decimal MontoDepositado { get; set; } = 0;

        public string? Observaciones { get; set; }

        public CuentaBancaria? CuentaBancaria { get; set; }
        public List<DetalleCaja>? DetallesCaja { get; set; }
    }
}
