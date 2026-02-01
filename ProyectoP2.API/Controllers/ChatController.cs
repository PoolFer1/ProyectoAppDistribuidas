using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;
using ProyectoP2.API.Services;

namespace ProyectoP2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly RabbitMQService _rabbitMQService;

        public ChatController(ApplicationDbContext context, RabbitMQService rabbitMQService)
        {
            _context = context;
            _rabbitMQService = rabbitMQService;
        }

        // GET: api/Chat/mensajes-nuevos/{clienteId}
        [HttpGet("mensajes-nuevos/{clienteId}")]
        public async Task<ActionResult<int>> GetMensajesNuevos(int clienteId)
        {
            var count = await _context.MensajesChat
                .Where(m => m.ClienteId == clienteId && m.TipoEmisor == "CLIENTE" && !m.Leido && m.EstadoEnCola == "PROCESADO")
                .CountAsync();

            return Ok(count);
        }

        // GET: api/Chat/mensajes/{clienteId}
        [HttpGet("mensajes/{clienteId}")]
        public async Task<ActionResult<IEnumerable<MensajeChat>>> GetMensajes(int clienteId)
        {
            // Solo mostrar mensajes que han sido procesados por el worker (pasaron por RabbitMQ)
            var mensajes = await _context.MensajesChat
                .Where(m => m.ClienteId == clienteId && m.EstadoEnCola == "PROCESADO")
                .OrderBy(m => m.FechaEnvio)
                .ToListAsync();

            return Ok(mensajes);
        }

        // POST: api/Chat/enviar-mensaje
        [HttpPost("enviar-mensaje")]
        public async Task<ActionResult<MensajeChat>> EnviarMensaje([FromBody] MensajeChat mensaje)
        {
            Console.WriteLine($"[ChatController] 📨 Recibiendo mensaje: ClienteId={mensaje.ClienteId}, Emisor={mensaje.Emisor}, Contenido='{mensaje.Mensaje}'");
            
            mensaje.FechaEnvio = DateTime.Now;
            mensaje.Leido = false;
            mensaje.EstadoEnCola = "PENDIENTE";

            _context.MensajesChat.Add(mensaje);
            await _context.SaveChangesAsync();

            Console.WriteLine($"[ChatController] 💾 Mensaje guardado en BD con ID: {mensaje.Id}");

            // Registrar en log: ENVIADO_A_COLA
            var log1 = new LogColaChat
            {
                MensajeId = mensaje.Id,
                Accion = "ENVIADO_A_COLA",
                DetalleEstado = $"Mensaje enviado a RabbitMQ | Cliente: {mensaje.ClienteId} | Emisor: {mensaje.Emisor} ({mensaje.TipoEmisor})",
                ContenidoMensaje = mensaje.Mensaje,
                FechaAccion = DateTime.Now
            };
            _context.LogColaChat.Add(log1);
            await _context.SaveChangesAsync();

            // Enviar a RabbitMQ
            try
            {
                Console.WriteLine($"[ChatController] 📤 Enviando mensaje ID:{mensaje.Id} a RabbitMQ...");
                
                mensaje.EstadoEnCola = "EN_COLA";
                await _context.SaveChangesAsync();

                _rabbitMQService.EnviarMensajeACola(mensaje);

                Console.WriteLine($"[ChatController] ✅ Mensaje ID:{mensaje.Id} enviado a RabbitMQ exitosamente");

                // Registrar en log: RECIBIDO_EN_COLA
                var log2 = new LogColaChat
                {
                    MensajeId = mensaje.Id,
                    Accion = "RECIBIDO_EN_COLA",
                    DetalleEstado = $"Mensaje en cola RabbitMQ esperando procesamiento | Cliente: {mensaje.ClienteId} | Emisor: {mensaje.Emisor} ({mensaje.TipoEmisor})",
                    ContenidoMensaje = mensaje.Mensaje,
                    FechaAccion = DateTime.Now
                };
                _context.LogColaChat.Add(log2);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ChatController] ❌ ERROR al enviar mensaje a RabbitMQ: {ex.Message}");
                Console.WriteLine($"[ChatController] Stack trace: {ex.StackTrace}");
                
                var logError = new LogColaChat
                {
                    MensajeId = mensaje.Id,
                    Accion = "ERROR",
                    DetalleEstado = $"Error al enviar a RabbitMQ: {ex.Message}",
                    ContenidoMensaje = mensaje.Mensaje,
                    FechaAccion = DateTime.Now
                };
                _context.LogColaChat.Add(logError);
                await _context.SaveChangesAsync();
            }

            return CreatedAtAction(nameof(GetMensajes), new { clienteId = mensaje.ClienteId }, mensaje);
        }

        // PUT: api/Chat/marcar-leido/{mensajeId}
        [HttpPut("marcar-leido/{mensajeId}")]
        public async Task<IActionResult> MarcarComoLeido(int mensajeId)
        {
            var mensaje = await _context.MensajesChat.FindAsync(mensajeId);
            if (mensaje == null)
                return NotFound();

            mensaje.Leido = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Chat/marcar-todos-leidos/{clienteId}
        [HttpPut("marcar-todos-leidos/{clienteId}")]
        public async Task<IActionResult> MarcarTodosLeidos(int clienteId)
        {
            var mensajes = await _context.MensajesChat
                .Where(m => m.ClienteId == clienteId && !m.Leido)
                .ToListAsync();

            foreach (var mensaje in mensajes)
            {
                mensaje.Leido = true;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
