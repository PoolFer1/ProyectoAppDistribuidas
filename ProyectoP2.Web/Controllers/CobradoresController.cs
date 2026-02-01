using Microsoft.AspNetCore.Mvc;
using ProyectoP2.Web.Models;
using System.Text;
using System.Text.Json;

namespace ProyectoP2.Web.Controllers
{
    public class CobradoresController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public CobradoresController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("MiApi");
            _apiUrl = "Cobradores";
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(_apiUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cobradores = JsonSerializer.Deserialize<List<Cobrador>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(cobradores);
            }
            return View(new List<Cobrador>());
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Cobrador cobrador)
        {
            if (!ModelState.IsValid)
            {
                return View(cobrador);
            }

            var json = JsonSerializer.Serialize(cobrador);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Cobrador creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al crear el cobrador");
            return View(cobrador);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cobrador = JsonSerializer.Deserialize<Cobrador>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(cobrador);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, Cobrador cobrador)
        {
            if (id != cobrador.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(cobrador);
            }

            var json = JsonSerializer.Serialize(cobrador);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_apiUrl}/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Cobrador actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al actualizar el cobrador");
            return View(cobrador);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Cobrador desactivado exitosamente";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
