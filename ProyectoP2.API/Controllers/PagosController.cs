using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PagosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pago>>> GetPagos()
        {
            return await _context.Pagos
                .Include(p => p.CuentaPorCobrar)
                    .ThenInclude(c => c!.Cliente)
                .Include(p => p.MetodoPago)
                .Include(p => p.CuentaBancaria)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pago>> GetPago(int id)
        {
            var pago = await _context.Pagos
                .Include(p => p.CuentaPorCobrar)
                .Include(p => p.MetodoPago)
                .Include(p => p.CuentaBancaria)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null) return NotFound();
            return pago;
        }

        [HttpPost]
        public async Task<ActionResult<Pago>> PostPago(Pago pago)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Asegurar que el Id sea 0 para una nueva inserción
                pago.Id = 0;

                // 1. Validar que la cuenta por cobrar exista
                var cuentaPorCobrar = await _context.CuentasPorCobrar.FindAsync(pago.CuentaPorCobrarId);
                if (cuentaPorCobrar == null)
                    return NotFound("Cuenta por cobrar no encontrada");

                // 2. Validar que el monto no exceda el saldo pendiente
                if (pago.MontoPagado > cuentaPorCobrar.SaldoPendiente)
                    return BadRequest("El monto del pago excede el saldo pendiente");

                // 3. Actualizar cuenta por cobrar
                cuentaPorCobrar.MontoPagado += pago.MontoPagado;
                cuentaPorCobrar.SaldoPendiente -= pago.MontoPagado;

                if (cuentaPorCobrar.SaldoPendiente <= 0)
                {
                    cuentaPorCobrar.Estado = "PAGADA";
                    
                    // Actualizar estado de la factura
                    var factura = await _context.Facturas.FindAsync(cuentaPorCobrar.FacturaId);
                    if (factura != null)
                        factura.Estado = "PAGADA";
                }

                // 4. Si el pago es con transferencia/depósito, crear movimiento bancario
                if (pago.CuentaBancariaId.HasValue)
                {
                    var cuenta = await _context.CuentasBancarias.FindAsync(pago.CuentaBancariaId.Value);
                    if (cuenta == null)
                        return NotFound("Cuenta bancaria no encontrada");

                    // Actualizar saldo de la cuenta
                    cuenta.SaldoActual += pago.MontoPagado;

                    // Crear movimiento bancario
                    var movimiento = new MovimientoBancario
                    {
                        CuentaBancariaId = pago.CuentaBancariaId.Value,
                        TipoMovimiento = "INGRESO",
                        Monto = pago.MontoPagado,
                        Concepto = $"Pago de cliente - Factura {cuentaPorCobrar.Factura?.NumeroFactura ?? "N/A"}",
                        ReferenciaFactura = pago.NumeroTransaccion,
                        FechaMovimiento = pago.FechaPago,
                        UsuarioResponsable = pago.UsuarioRegistro ?? "Sistema"
                    };
                    _context.MovimientosBancarios.Add(movimiento);
                }

                // 5. Guardar el pago
                if (pago.FechaPago == default)
                    pago.FechaPago = DateTime.Now;

                _context.Pagos.Add(pago);
                await _context.SaveChangesAsync();

                // 6. Confirmar transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetPago", new { id = pago.Id }, pago);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMessage = ex.InnerException?.Message ?? "";
                var fullError = $"Error al registrar el pago: {ex.Message}. Inner: {innerMessage}";
                Console.WriteLine($"ERROR EN PAGO: {fullError}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, fullError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePago(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();

            _context.Pagos.Remove(pago);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
