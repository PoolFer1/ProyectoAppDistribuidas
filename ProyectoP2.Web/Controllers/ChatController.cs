using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly HttpClient _client;

        public ChatController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        // GET: /Chat/Index?clienteId=X (Vista de empleado - historial)
        public async Task<IActionResult> Index(int clienteId)
        {
            // Obtener datos del cliente
            var clienteResponse = await _client.GetAsync($"Clientes/{clienteId}");
            Cliente? cliente = null;

            if (clienteResponse.IsSuccessStatusCode)
            {
                var clienteJson = await clienteResponse.Content.ReadAsStringAsync();
                cliente = JsonConvert.DeserializeObject<Cliente>(clienteJson);
            }

            ViewBag.Cliente = cliente;
            ViewBag.ClienteId = clienteId;

            return View();
        }

        // API para obtener mensajes (usado por AJAX)
        [HttpGet]
        public async Task<IActionResult> ObtenerMensajes(int clienteId)
        {
            try
            {
                Console.WriteLine($"[Web.ChatController] 🔍 Obteniendo mensajes para clienteId: {clienteId}");
                Console.WriteLine($"[Web.ChatController] 🌐 URL Base del HttpClient: {_client.BaseAddress}");
                Console.WriteLine($"[Web.ChatController] 📡 Llamando a: Chat/mensajes/{clienteId}");
                
                var response = await _client.GetAsync($"Chat/mensajes/{clienteId}");
                
                Console.WriteLine($"[Web.ChatController] 📊 Status Code: {response.StatusCode}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Web.ChatController] ✅ Respuesta recibida: {json.Length} caracteres");
                    var mensajes = JsonConvert.DeserializeObject<List<MensajeChat>>(json);
                    return Json(mensajes);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Web.ChatController] ❌ Error en API: {response.StatusCode} - {errorContent}");
                }

                return Json(new List<MensajeChat>());
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[Web.ChatController] ⚠️ HttpRequestException: {ex.Message}");
                Console.WriteLine($"[Web.ChatController] Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { error = "No se pudo conectar a la API", detalle = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Web.ChatController] ⚠️ Exception: {ex.Message}");
                Console.WriteLine($"[Web.ChatController] Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Error interno", detalle = ex.Message });
            }
        }

        // API para enviar mensaje
        [HttpPost]
        public async Task<IActionResult> EnviarMensaje([FromBody] MensajeChat mensaje)
        {
            try
            {
                Console.WriteLine($"[Web.ChatController] 📨 Enviando mensaje: ClienteId={mensaje.ClienteId}, Emisor={mensaje.Emisor}, Contenido='{mensaje.Mensaje}'");
                
                var json = JsonConvert.SerializeObject(mensaje);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                Console.WriteLine($"[Web.ChatController] 📡 URL completa: {_client.BaseAddress}Chat/enviar-mensaje");
                
                var response = await _client.PostAsync("Chat/enviar-mensaje", content);

                Console.WriteLine($"[Web.ChatController] 📊 Status Code: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Web.ChatController] ✅ Mensaje enviado exitosamente");
                    var nuevoMensaje = JsonConvert.DeserializeObject<MensajeChat>(responseJson);
                    return Json(new { exito = true, mensaje = nuevoMensaje });
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Web.ChatController] ❌ Error en API: {response.StatusCode} - {errorContent}");
                }

                return Json(new { exito = false });
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[Web.ChatController] ⚠️ HttpRequestException al enviar: {ex.Message}");
                Console.WriteLine($"[Web.ChatController] Stack trace: {ex.StackTrace}");
                return Json(new { exito = false, error = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Web.ChatController] ⚠️ Exception al enviar: {ex.Message}");
                Console.WriteLine($"[Web.ChatController] Stack trace: {ex.StackTrace}");
                return Json(new { exito = false, error = ex.Message });
            }
        }

        // API para marcar todos como leídos
        [HttpPost]
        public async Task<IActionResult> MarcarTodosLeidos(int clienteId)
        {
            var response = await _client.PutAsync($"Chat/marcar-todos-leidos/{clienteId}", null);
            
            if (response.IsSuccessStatusCode)
            {
                return Json(new { exito = true });
            }

            return Json(new { exito = false });
        }
    }
}
