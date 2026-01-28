using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentasBancariasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CuentasBancariasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuentaBancaria>>> GetCuentasBancarias()
        {
            return await _context.CuentasBancarias.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CuentaBancaria>> GetCuentaBancaria(int id)
        {
            var cuenta = await _context.CuentasBancarias.FindAsync(id);
            if (cuenta == null) return NotFound();
            return cuenta;
        }

        [HttpPost]
        public async Task<ActionResult<CuentaBancaria>> PostCuentaBancaria(CuentaBancaria cuenta)
        {
            if (cuenta.FechaCreacion == default) cuenta.FechaCreacion = DateTime.Now;

            _context.CuentasBancarias.Add(cuenta);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetCuentaBancaria", new { id = cuenta.Id }, cuenta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCuentaBancaria(int id, CuentaBancaria cuenta)
        {
            if (id != cuenta.Id) return BadRequest();
            _context.Entry(cuenta).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.CuentasBancarias.Any(e => e.Id == id)) return NotFound(); else throw; }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCuentaBancaria(int id)
        {
            var cuenta = await _context.CuentasBancarias.FindAsync(id);
            if (cuenta == null) return NotFound();
            _context.CuentasBancarias.Remove(cuenta);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
