using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentasVencidasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CuentasVencidasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCuentasVencidas()
        {
            try
            {
                var fechaActual = DateTime.Now.Date;

                var cuentasVencidas = await _context.CuentasPorCobrar
                    .Include(c => c.Factura)
                        .ThenInclude(f => f.Cliente)
                    .Include(c => c.Factura)
                        .ThenInclude(f => f.CondicionPago)
                    .Where(c => c.Estado == "PENDIENTE" && c.SaldoPendiente > 0)
                    .Select(c => new
                    {
                        c.Id,
                        c.FacturaId,
                        NumeroFactura = c.Factura.NumeroFactura,
                        // Datos del Cliente
                        ClienteId = c.Factura.ClienteId,
                        ClienteNombre = c.Factura.Cliente.NombreCompleto,
                        ClienteCedula = c.Factura.Cliente.Cedula,
                        // Datos financieros
                        c.MontoTotal,
                        c.MontoPagado,
                        c.SaldoPendiente,
                        // Condición de pago y vencimiento
                        CondicionPagoId = c.Factura.CondicionPagoId,
                        CondicionPago = c.Factura.CondicionPago != null ? c.Factura.CondicionPago.Nombre : "Sin condición",
                        DiasPlazo = c.Factura.CondicionPago != null ? c.Factura.CondicionPago.Dias : 0,
                        FechaFactura = c.FechaEmision,
                        FechaVencimiento = c.Factura.CondicionPago != null 
                            ? c.FechaEmision.AddDays(c.Factura.CondicionPago.Dias)
                            : c.FechaEmision,
                        // Calcular días de atraso
                        DiasVencidos = c.Factura.CondicionPago != null
                            ? (int)(fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago.Dias)).TotalDays
                            : 0,
                        c.Estado,
                        // Cobrador asignado
                        CobradorId = c.CobradorId,
                        Cobrador = c.Cobrador != null ? c.Cobrador.NombreCompleto : "Sin asignar"
                    })
                    .ToListAsync();

                // Filtrar solo las que están realmente vencidas (fecha vencimiento < fecha actual)
                var vencidas = cuentasVencidas
                    .Where(c => c.FechaVencimiento < fechaActual)
                    .OrderByDescending(c => c.DiasVencidos)
                    .ToList();

                return Ok(vencidas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener cuentas vencidas", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetCuentaVencida(int id)
        {
            try
            {
                var fechaActual = DateTime.Now.Date;

                var cuenta = await _context.CuentasPorCobrar
                    .Include(c => c.Factura)
                        .ThenInclude(f => f.Cliente)
                    .Include(c => c.Factura)
                        .ThenInclude(f => f.CondicionPago)
                    .Include(c => c.Cobrador)
                    .Include(c => c.Pagos)
                    .Where(c => c.Id == id)
                    .Select(c => new
                    {
                        c.Id,
                        c.FacturaId,
                        NumeroFactura = c.Factura.NumeroFactura,
                        // Datos del Cliente
                        ClienteId = c.Factura.ClienteId,
                        ClienteNombre = c.Factura.Cliente.NombreCompleto,
                        ClienteCedula = c.Factura.Cliente.Cedula,
                        ClienteTelefono = c.Factura.Cliente.Telefono,
                        ClienteDireccion = c.Factura.Cliente.Direccion,
                        // Datos financieros
                        c.MontoTotal,
                        c.MontoPagado,
                        c.SaldoPendiente,
                        // Condición de pago y vencimiento
                        CondicionPagoId = c.Factura.CondicionPagoId,
                        CondicionPago = c.Factura.CondicionPago != null ? c.Factura.CondicionPago.Nombre : "Sin condición",
                        DiasPlazo = c.Factura.CondicionPago != null ? c.Factura.CondicionPago.Dias : 0,
                        FechaFactura = c.FechaEmision,
                        FechaVencimiento = c.Factura.CondicionPago != null
                            ? c.FechaEmision.AddDays(c.Factura.CondicionPago.Dias)
                            : c.FechaEmision,
                        DiasVencidos = c.Factura.CondicionPago != null
                            ? (int)(fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago.Dias)).TotalDays
                            : 0,
                        c.Estado,
                        // Cobrador
                        CobradorId = c.CobradorId,
                        Cobrador = c.Cobrador != null ? c.Cobrador.NombreCompleto : "Sin asignar",
                        // Historial de pagos
                        Pagos = c.Pagos.Select(p => new
                        {
                            p.Id,
                            p.FechaPago,
                            p.MontoPagado,
                            MetodoPago = p.MetodoPago != null ? p.MetodoPago.Nombre : "N/A",
                            p.NumeroTransaccion,
                            p.Observaciones
                        }).OrderByDescending(p => p.FechaPago).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (cuenta == null)
                {
                    return NotFound();
                }

                return Ok(cuenta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener cuenta vencida", error = ex.Message });
            }
        }

        // Estadísticas de cuentas vencidas
        [HttpGet("estadisticas")]
        public async Task<ActionResult<object>> GetEstadisticas()
        {
            try
            {
                var fechaActual = DateTime.Now.Date;

                var cuentasPendientes = await _context.CuentasPorCobrar
                    .Include(c => c.Factura)
                        .ThenInclude(f => f.CondicionPago)
                    .Where(c => c.Estado == "PENDIENTE" && c.SaldoPendiente > 0)
                    .ToListAsync();

                var vencidas = cuentasPendientes
                    .Where(c => c.Factura.CondicionPago != null &&
                               c.FechaEmision.AddDays(c.Factura.CondicionPago.Dias) < fechaActual)
                    .ToList();

                var totalVencido = vencidas.Sum(c => c.SaldoPendiente);
                var cantidadVencidas = vencidas.Count;

                // Agrupar por rango de días vencidos
                var vencidas0a30 = vencidas.Where(c => 
                    (fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago!.Dias)).TotalDays <= 30).Sum(c => c.SaldoPendiente);
                
                var vencidas31a60 = vencidas.Where(c =>
                {
                    var dias = (fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago!.Dias)).TotalDays;
                    return dias > 30 && dias <= 60;
                }).Sum(c => c.SaldoPendiente);

                var vencidas61a90 = vencidas.Where(c =>
                {
                    var dias = (fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago!.Dias)).TotalDays;
                    return dias > 60 && dias <= 90;
                }).Sum(c => c.SaldoPendiente);

                var vencidasMas90 = vencidas.Where(c =>
                    (fechaActual - c.FechaEmision.AddDays(c.Factura.CondicionPago!.Dias)).TotalDays > 90).Sum(c => c.SaldoPendiente);

                return Ok(new
                {
                    TotalVencido = totalVencido,
                    CantidadVencidas = cantidadVencidas,
                    Vencidas0a30 = vencidas0a30,
                    Vencidas31a60 = vencidas31a60,
                    Vencidas61a90 = vencidas61a90,
                    VencidasMas90 = vencidasMas90
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener estadísticas", error = ex.Message });
            }
        }
    }
}
