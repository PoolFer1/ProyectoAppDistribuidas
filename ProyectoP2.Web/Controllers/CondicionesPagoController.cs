using Microsoft.AspNetCore.Mvc;
using ProyectoP2.Web.Models;
using System.Text;
using System.Text.Json;

namespace ProyectoP2.Web.Controllers
{
    public class CondicionesPagoController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public CondicionesPagoController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("MiApi");
            _apiUrl = "CondicionesPago";
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(_apiUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var condiciones = JsonSerializer.Deserialize<List<CondicionPago>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(condiciones);
            }
            return View(new List<CondicionPago>());
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CondicionPago condicion)
        {
            if (!ModelState.IsValid)
            {
                return View(condicion);
            }

            var json = JsonSerializer.Serialize(condicion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Condición de pago creada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al crear la condición de pago");
            return View(condicion);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var condicion = JsonSerializer.Deserialize<CondicionPago>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(condicion);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CondicionPago condicion)
        {
            if (id != condicion.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(condicion);
            }

            var json = JsonSerializer.Serialize(condicion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_apiUrl}/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Condición de pago actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al actualizar la condición de pago");
            return View(condicion);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Condición de pago eliminada exitosamente";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
