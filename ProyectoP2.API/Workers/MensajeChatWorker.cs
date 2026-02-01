using Microsoft.EntityFrameworkCore;
using ProyectoP2.API.Data;
using ProyectoP2.API.Models;
using ProyectoP2.API.Services;

namespace ProyectoP2.API.Workers
{
    public class MensajeChatWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly RabbitMQService _rabbitMQService;

        public MensajeChatWorker(IServiceProvider serviceProvider, RabbitMQService rabbitMQService)
        {
            _serviceProvider = serviceProvider;
            _rabbitMQService = rabbitMQService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Esperar un poco para que la aplicación termine de iniciar
            await Task.Delay(3000, stoppingToken);

            Console.WriteLine("[Worker] Iniciando worker de mensajes de chat...");

            await _rabbitMQService.Consumir(async mensaje =>
            {
                await ProcesarMensaje(mensaje);
            });

            // Mantener el worker vivo
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task ProcesarMensaje(MensajeChat mensaje)
        {
            Console.WriteLine($"[Worker] 📥 INICIANDO procesamiento mensaje ID:{mensaje.Id} | Contenido: '{mensaje.Mensaje}'");
            
            try
            {
                // ⏱️ DELAY PARA EVIDENCIA ACADÉMICA - Los mensajes tardan 15 segundos en procesarse
                Console.WriteLine($"[Worker] ⏳ Mensaje {mensaje.Id} esperando 15 segundos para simular procesamiento...");
                await Task.Delay(15000); // 15 segundos de delay para capturar evidencia en RabbitMQ
                
                Console.WriteLine($"[Worker] 🔄 Procesando mensaje {mensaje.Id} en base de datos...");
                
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Buscar el mensaje en la base de datos
                var mensajeDb = await context.MensajesChat.FindAsync(mensaje.Id);

                if (mensajeDb != null)
                {
                    // Actualizar estado del mensaje
                    mensajeDb.EstadoEnCola = "PROCESADO";
                    mensajeDb.FechaProcesado = DateTime.Now;

                    // Registrar en log de colas con contenido completo
                    var log = new LogColaChat
                    {
                        MensajeId = mensaje.Id,
                        Accion = "PROCESADO",
                        DetalleEstado = $"Mensaje procesado correctamente por el worker | Cliente: {mensajeDb.ClienteId} | Emisor: {mensajeDb.Emisor} ({mensajeDb.TipoEmisor})",
                        ContenidoMensaje = mensajeDb.Mensaje,
                        FechaAccion = DateTime.Now
                    };

                    context.LogColaChat.Add(log);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[Worker] ✅ Mensaje {mensaje.Id} procesado exitosamente y marcado como PROCESADO");
                }
                else
                {
                    Console.WriteLine($"[Worker] ❌ Mensaje {mensaje.Id} no encontrado en BD");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Worker] ⚠️ Error procesando mensaje {mensaje.Id}: {ex.Message}");
                Console.WriteLine($"[Worker] Stack trace: {ex.StackTrace}");
                throw; // Re-lanzar para que RabbitMQ reencole el mensaje
            }
        }
    }
}
