using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class ClientesController : Controller
    {
        private readonly HttpClient _client;

        public ClientesController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        // GET: Clientes (Con Buscador)
        public async Task<IActionResult> Index(string busqueda)
        {
            List<Cliente> lista = new List<Cliente>();
            var response = await _client.GetAsync("Clientes");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonConvert.DeserializeObject<List<Cliente>>(json)!;
            }

            // Lógica de búsqueda
            if (!string.IsNullOrEmpty(busqueda))
            {
                busqueda = busqueda.ToLower();
                lista = lista.Where(c =>
                    (c.NombreCompleto != null && c.NombreCompleto.ToLower().Contains(busqueda)) ||
                    (c.Cedula != null && c.Cedula.ToLower().Contains(busqueda)) ||
                    (c.Correo != null && c.Correo.ToLower().Contains(busqueda))
                ).ToList();
            }

            ViewData["BusquedaActual"] = busqueda;
            return View(lista);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (cliente.FechaRegistro == default)
                cliente.FechaRegistro = DateTime.Now;

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(cliente);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await _client.PostAsync("Clientes", content);
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"Clientes/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var cliente = JsonConvert.DeserializeObject<Cliente>(json);
                return View(cliente);
            }

            return NotFound();
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(cliente);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"Clientes/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(cliente);
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"Clientes/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
