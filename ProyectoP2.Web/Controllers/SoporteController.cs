using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class SoporteController : Controller
    {
        private readonly HttpClient _client;

        public SoporteController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        // GET: /Soporte/Bandeja
        public IActionResult Bandeja()
        {
            return View();
        }

        // POST: /Soporte/ValidarCedula
        [HttpPost]
        public async Task<IActionResult> ValidarCedula(string cedula)
        {
            var response = await _client.GetAsync("Clientes");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var clientes = JsonConvert.DeserializeObject<List<Cliente>>(json);
                var cliente = clientes?.FirstOrDefault(c => c.Cedula == cedula);

                if (cliente != null)
                {
                    // Cliente existe
                    return Json(new { 
                        existe = true, 
                        clienteId = cliente.Id,
                        nombreCompleto = cliente.NombreCompleto 
                    });
                }
            }

            // Cliente no existe
            return Json(new { existe = false });
        }

        // POST: /Soporte/RegistrarCliente
        [HttpPost]
        public async Task<IActionResult> RegistrarCliente([FromBody] Cliente cliente)
        {
            cliente.FechaRegistro = DateTime.Now;

            var json = JsonConvert.SerializeObject(cliente);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("Clientes", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var nuevoCliente = JsonConvert.DeserializeObject<Cliente>(responseJson);
                
                return Json(new { 
                    exito = true, 
                    clienteId = nuevoCliente?.Id,
                    nombreCompleto = nuevoCliente?.NombreCompleto 
                });
            }

            return Json(new { exito = false, mensaje = "Error al registrar cliente" });
        }
    }
}
