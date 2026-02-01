using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CondicionesPagoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CondicionesPagoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CondicionPago>>> GetCondicionesPago()
        {
            return await _context.CondicionesPago
                .Where(c => c.Activo)
                .OrderBy(c => c.Dias)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CondicionPago>> GetCondicionPago(int id)
        {
            var condicion = await _context.CondicionesPago.FindAsync(id);

            if (condicion == null)
            {
                return NotFound();
            }

            return condicion;
        }

        [HttpPost]
        public async Task<ActionResult<CondicionPago>> PostCondicionPago(CondicionPago condicion)
        {
            condicion.Id = 0;
            condicion.FechaCreacion = DateTime.Now;
            _context.CondicionesPago.Add(condicion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCondicionPago), new { id = condicion.Id }, condicion);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCondicionPago(int id, CondicionPago condicion)
        {
            if (id != condicion.Id)
            {
                return BadRequest();
            }

            _context.Entry(condicion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.CondicionesPago.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCondicionPago(int id)
        {
            var condicion = await _context.CondicionesPago.FindAsync(id);
            if (condicion == null)
            {
                return NotFound();
            }

            condicion.Activo = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
