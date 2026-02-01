using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CajasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CajasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CajaDiaria>>> GetCajas()
        {
            return await _context.CajasDiarias
                .Include(c => c.CuentaBancaria)
                .OrderByDescending(c => c.Fecha)
                .Take(30)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CajaDiaria>> GetCaja(int id)
        {
            var caja = await _context.CajasDiarias
                .Include(c => c.CuentaBancaria)
                .Include(c => c.DetallesCaja)
                    .ThenInclude(d => d.MetodoPago)
                .Include(c => c.DetallesCaja)
                    .ThenInclude(d => d.Factura)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caja == null)
            {
                return NotFound();
            }

            return caja;
        }

        [HttpGet("abierta")]
        public async Task<ActionResult<CajaDiaria>> GetCajaAbierta()
        {
            var caja = await _context.CajasDiarias
                .Include(c => c.CuentaBancaria)
                .FirstOrDefaultAsync(c => c.Estado == "ABIERTA");

            return Ok(caja);
        }

        [HttpPost("abrir")]
        public async Task<ActionResult<CajaDiaria>> AbrirCaja(CajaDiaria caja)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Verificar si ya hay una caja abierta
                var cajaAbierta = await _context.CajasDiarias
                    .FirstOrDefaultAsync(c => c.Estado == "ABIERTA");

                if (cajaAbierta != null)
                {
                    return BadRequest(new { mensaje = "Ya existe una caja abierta. Ciérrela primero." });
                }

                // Crear caja
                caja.Id = 0;
                caja.Fecha = DateTime.Today;
                caja.FechaApertura = DateTime.Now;
                caja.Estado = "ABIERTA";
                caja.TotalEfectivo = caja.MontoApertura;
                caja.TotalGeneral = caja.MontoApertura;

                _context.CajasDiarias.Add(caja);
                await _context.SaveChangesAsync();

                // Si hay monto de apertura, registrar retiro de banco
                if (caja.MontoApertura > 0)
                {
                    var movimiento = new MovimientoBancario
                    {
                        Id = 0,
                        CuentaBancariaId = caja.CuentaBancariaOrigenId,
                        TipoMovimiento = "EGRESO",
                        Monto = caja.MontoApertura,
                        FechaMovimiento = DateTime.Now,
                        Concepto = $"APERTURA CAJA #{caja.Id}",
                        ReferenciaFactura = $"CAJA-{caja.Id}"
                    };

                    _context.MovimientosBancarios.Add(movimiento);

                    // Actualizar saldo cuenta
                    var cuenta = await _context.CuentasBancarias.FindAsync(caja.CuentaBancariaOrigenId);
                    if (cuenta != null)
                    {
                        cuenta.SaldoActual -= caja.MontoApertura;
                    }

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return CreatedAtAction(nameof(GetCaja), new { id = caja.Id }, caja);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al abrir caja", error = ex.Message });
            }
        }

        [HttpPost("{id}/cerrar")]
        public async Task<ActionResult> CerrarCaja(int id, [FromBody] decimal montoDepositado)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var caja = await _context.CajasDiarias
                    .Include(c => c.CuentaBancaria)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (caja == null)
                {
                    return NotFound();
                }

                if (caja.Estado == "CERRADA")
                {
                    return BadRequest(new { mensaje = "La caja ya está cerrada" });
                }

                // Cerrar caja
                caja.Estado = "CERRADA";
                caja.FechaCierre = DateTime.Now;
                caja.MontoDepositado = montoDepositado;

                // Si hay depósito, registrar en banco
                if (montoDepositado > 0)
                {
                    var movimiento = new MovimientoBancario
                    {
                        Id = 0,
                        CuentaBancariaId = caja.CuentaBancariaOrigenId,
                        TipoMovimiento = "INGRESO",
                        Monto = montoDepositado,
                        FechaMovimiento = DateTime.Now,
                        Concepto = $"CIERRE CAJA #{caja.Id}",
                        ReferenciaFactura = $"CAJA-{caja.Id}"
                    };

                    _context.MovimientosBancarios.Add(movimiento);

                    // Actualizar saldo cuenta
                    var cuenta = await _context.CuentasBancarias.FindAsync(caja.CuentaBancariaOrigenId);
                    if (cuenta != null)
                    {
                        cuenta.SaldoActual += montoDepositado;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Caja cerrada exitosamente" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al cerrar caja", error = ex.Message });
            }
        }

        [HttpPost("{id}/registrar-venta")]
        public async Task<ActionResult> RegistrarVenta(int id, DetalleCaja detalle)
        {
            try
            {
                var caja = await _context.CajasDiarias.FindAsync(id);
                if (caja == null || caja.Estado != "ABIERTA")
                {
                    return BadRequest(new { mensaje = "No hay caja abierta" });
                }

                detalle.Id = 0;
                detalle.CajaDiariaId = id;
                detalle.TipoMovimiento = "VENTA";
                detalle.FechaRegistro = DateTime.Now;

                _context.DetallesCaja.Add(detalle);

                // Actualizar totales - SOLO EFECTIVO suma al saldo real
                var metodoPago = await _context.MetodosPago.FindAsync(detalle.MetodoPagoId);
                if (metodoPago != null)
                {
                    if (metodoPago.Nombre.ToUpper().Contains("EFECTIVO"))
                    {
                        caja.TotalEfectivo += detalle.Monto;
                        caja.TotalGeneral += detalle.Monto; // Solo efectivo suma al total general
                    }
                    else if (metodoPago.Nombre.ToUpper().Contains("TARJETA"))
                    {
                        caja.TotalTarjeta += detalle.Monto; // Solo informativo, no suma a caja
                    }
                    else if (metodoPago.Nombre.ToUpper().Contains("TRANSFERENCIA"))
                    {
                        caja.TotalTransferencia += detalle.Monto; // Solo informativo, no suma a caja
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Venta registrada en caja" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al registrar venta", error = ex.Message });
            }
        }
    }
}
