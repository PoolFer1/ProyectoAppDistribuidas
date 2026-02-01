using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using ProyectoP2.API.Models;

namespace ProyectoP2.API.Services
{
    public class RabbitMQService : IDisposable
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private readonly string _queueName = "mensajes_chat_queue";

        public RabbitMQService(string hostname, string username, string password)
        {
            var factory = new ConnectionFactory
            {
                HostName = hostname,
                UserName = username,
                Password = password,
                Port = 5672
            };

            _connection = factory.CreateConnectionAsync().Result;
            _channel = _connection.CreateChannelAsync().Result;

            // Declarar la cola (si no existe, la crea)
            _channel.QueueDeclareAsync(
                queue: _queueName,
                durable: true,  // Persistente
                exclusive: false,
                autoDelete: false,
                arguments: null
            ).Wait();
        }

        /// <summary>
        /// Envía un mensaje a la cola de RabbitMQ
        /// </summary>
        public async Task EnviarMensajeAColaAsync(MensajeChat mensaje)
        {
            var json = JsonSerializer.Serialize(mensaje);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                Persistent = true // Mensaje persistente
            };

            await _channel.BasicPublishAsync(
                exchange: "",
                routingKey: _queueName,
                mandatory: false,
                basicProperties: properties,
                body: body
            );

            Console.WriteLine($"[RabbitMQ] ✉️ Mensaje ID:{mensaje.Id} enviado a cola | Emisor: {mensaje.Emisor} | Contenido: '{mensaje.Mensaje}'");
        }

        /// <summary>
        /// Envía un mensaje a la cola de RabbitMQ (versión síncrona para compatibilidad)
        /// </summary>
        public void EnviarMensajeACola(MensajeChat mensaje)
        {
            EnviarMensajeAColaAsync(mensaje).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Obtiene el número de mensajes en la cola
        /// </summary>
        public uint ObtenerConteoMensajesEnCola()
        {
            var result = _channel.QueueDeclarePassiveAsync(_queueName).Result;
            return result.MessageCount;
        }

        /// <summary>
        /// Registra un consumidor para procesar mensajes de la cola
        /// </summary>
        public async Task Consumir(Func<MensajeChat, Task> onMessageReceived)
        {
            // Configurar QoS para procesar un mensaje a la vez
            await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var mensaje = JsonSerializer.Deserialize<MensajeChat>(json);

                    if (mensaje != null)
                    {
                        Console.WriteLine($"[RabbitMQ] Mensaje recibido de cola: {mensaje.Id} de {mensaje.Emisor} - Contenido: '{mensaje.Mensaje}'");
                        
                        // Procesar el mensaje de forma asíncrona
                        await onMessageReceived(mensaje);
                    }

                    // Confirmar que el mensaje fue procesado
                    await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
                    Console.WriteLine($"[RabbitMQ] Mensaje {mensaje?.Id} confirmado (ACK)");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RabbitMQ] Error procesando mensaje: {ex.Message}");
                    // En caso de error, rechazar el mensaje y reencolarlo
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _queueName,
                autoAck: false, // Confirmación manual
                consumer: consumer
            );

            Console.WriteLine("[RabbitMQ] Consumidor iniciado, esperando mensajes...");
        }

        public void Dispose()
        {
            _channel?.CloseAsync().Wait();
            _connection?.CloseAsync().Wait();
        }
    }
}
