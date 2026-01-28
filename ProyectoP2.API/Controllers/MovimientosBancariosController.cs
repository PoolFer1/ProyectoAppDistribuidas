using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientosBancariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MovimientosBancariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimientoBancario>>> GetMovimientosBancarios()
        {
            return await _context.MovimientosBancarios
                .Include(m => m.CuentaBancaria)
                .OrderByDescending(m => m.FechaMovimiento)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovimientoBancario>> GetMovimientoBancario(int id)
        {
            var movimiento = await _context.MovimientosBancarios
                .Include(m => m.CuentaBancaria)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (movimiento == null) return NotFound();
            return movimiento;
        }

        [HttpPost]
        public async Task<ActionResult<MovimientoBancario>> PostMovimientoBancario(MovimientoBancario movimiento)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // 1. Obtener la cuenta bancaria
                var cuenta = await _context.CuentasBancarias.FindAsync(movimiento.CuentaBancariaId);
                if (cuenta == null) return NotFound("Cuenta bancaria no encontrada");

                // 2. Actualizar saldo según tipo de movimiento
                if (movimiento.TipoMovimiento == "INGRESO")
                {
                    cuenta.SaldoActual += movimiento.Monto;
                }
                else if (movimiento.TipoMovimiento == "EGRESO")
                {
                    if (cuenta.SaldoActual < movimiento.Monto)
                        return BadRequest("Saldo insuficiente");
                    
                    cuenta.SaldoActual -= movimiento.Monto;
                }

                // 3. Guardar movimiento
                if (movimiento.FechaMovimiento == default)
                    movimiento.FechaMovimiento = DateTime.Now;

                _context.MovimientosBancarios.Add(movimiento);
                await _context.SaveChangesAsync();

                // 4. Confirmar transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetMovimientoBancario", new { id = movimiento.Id }, movimiento);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovimientoBancario(int id)
        {
            var movimiento = await _context.MovimientosBancarios.FindAsync(id);
            if (movimiento == null) return NotFound();
            
            _context.MovimientosBancarios.Remove(movimiento);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
