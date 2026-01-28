using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoP2.Web.Models;
using System.Text;

namespace ProyectoP2.Web.Controllers
{
    public class PagosController : Controller
    {
        private readonly HttpClient _client;

        public PagosController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("MiApi");
        }

        public async Task<IActionResult> Registrar(int id)
        {
            // Obtener la cuenta por cobrar
            CuentaPorCobrar? cuenta = null;
            var response = await _client.GetAsync($"CuentasPorCobrar/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                cuenta = JsonConvert.DeserializeObject<CuentaPorCobrar>(json);
            }

            if (cuenta == null || cuenta.Estado != "PENDIENTE")
            {
                TempData["Error"] = "La cuenta no existe o ya está pagada";
                return RedirectToAction("Index", "CuentasPorCobrar");
            }

            // Cargar datos para los dropdowns
            await CargarMetodosPago();
            await CargarCuentasBancarias();

            ViewBag.Cuenta = cuenta;
            return View(new Pago { CuentaPorCobrarId = id, MontoPagado = cuenta.SaldoPendiente });
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(Pago pago)
        {
            if (!ModelState.IsValid)
            {
                // Si hay errores de validación, recargar datos
                var responseValidation = await _client.GetAsync($"CuentasPorCobrar/{pago.CuentaPorCobrarId}");
                if (responseValidation.IsSuccessStatusCode)
                {
                    var jsonCuenta = await responseValidation.Content.ReadAsStringAsync();
                    ViewBag.Cuenta = JsonConvert.DeserializeObject<CuentaPorCobrar>(jsonCuenta);
                }

                await CargarMetodosPago();
                await CargarCuentasBancarias();
                return View(pago);
            }

            try
            {
                pago.UsuarioRegistro = "Admin";
                pago.FechaPago = DateTime.Now;

                var json = JsonConvert.SerializeObject(pago);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("Pagos", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Pago registrado exitosamente";
                    return RedirectToAction("Detalle", "CuentasPorCobrar", new { id = pago.CuentaPorCobrarId });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error del servidor: {error}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al procesar el pago: {ex.Message}");
            }

            // Si hay error, recargar datos
            var responseCuenta = await _client.GetAsync($"CuentasPorCobrar/{pago.CuentaPorCobrarId}");
            if (responseCuenta.IsSuccessStatusCode)
            {
                var jsonCuenta = await responseCuenta.Content.ReadAsStringAsync();
                ViewBag.Cuenta = JsonConvert.DeserializeObject<CuentaPorCobrar>(jsonCuenta);
            }

            await CargarMetodosPago();
            await CargarCuentasBancarias();
            return View(pago);
        }

        private async Task CargarMetodosPago()
        {
            var metodos = new List<MetodoPago>();
            try
            {
                var response = await _client.GetAsync("MetodosPago");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    metodos = JsonConvert.DeserializeObject<List<MetodoPago>>(json)!;
                    metodos = metodos.Where(m => m.Activo).ToList();
                }
            }
            catch { }

            ViewBag.MetodosPago = new SelectList(metodos, "Id", "Nombre");
        }

        private async Task CargarCuentasBancarias()
        {
            var cuentas = new List<CuentaBancaria>();
            try
            {
                var response = await _client.GetAsync("CuentasBancarias");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    cuentas = JsonConvert.DeserializeObject<List<CuentaBancaria>>(json)!;
                    cuentas = cuentas.Where(c => c.Activo).ToList();
                }
            }
            catch { }

            ViewBag.CuentasBancarias = new SelectList(cuentas, "Id", "NombreBanco");
        }
    }
}
