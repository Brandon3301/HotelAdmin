using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class ReservacionesController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public ReservacionesController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        
        private HttpClient ObtenerClienteApi() => _clientFactory.CreateClient("HotelAPI");

        // GET: Reservaciones
        public async Task<IActionResult> Index()
        {
            var clienteHttp = ObtenerClienteApi();

            // Usamos rutas relativas de forma segura
            var respuesta = await clienteHttp.GetAsync("api/reservaciones");

            if (respuesta.IsSuccessStatusCode)
            {
                var reservaciones = await respuesta.Content.ReadFromJsonAsync<List<Reservacion>>();
                return View(reservaciones ?? new List<Reservacion>());
            }

            return View(new List<Reservacion>());
        }

        // GET: Reservaciones/Buscar
        public async Task<IActionResult> Buscar(string id)
        {
            List<Reservacion> resultados = new List<Reservacion>();

            if (!string.IsNullOrEmpty(id))
            {
                var clienteHttp = ObtenerClienteApi();
                
                var respuesta = await clienteHttp.GetAsync($"api/reservaciones/buscar/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    var reservacionEncontrada = await respuesta.Content.ReadFromJsonAsync<Reservacion>();
                    if (reservacionEncontrada != null)
                    {
                        resultados.Add(reservacionEncontrada); 
                    }
                }

                ViewData["CriterioActual"] = id; 
            }

            return View(resultados);
        }

        // GET: Reservaciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegables();
            return View(new Reservacion());// se decalra nuevo valor para no enviar un valor null
        }

        // POST: Reservaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservacion nuevaReservacion)
        {
            if (ModelState.IsValid)
            {
                var clienteHttp = ObtenerClienteApi();
                var respuesta = await clienteHttp.PostAsJsonAsync("api/reservaciones", nuevaReservacion);

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }

                string mensajeError = await respuesta.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, mensajeError);
            }

            await CargarListasDesplegables();
            return View(nuevaReservacion);
        }

        // GET: Reservaciones/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/reservaciones/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var reservacion = await respuesta.Content.ReadFromJsonAsync<Reservacion>();
                if (reservacion != null)
                {
                    await CargarListasDesplegables(); // Cargamos los selects
                    return View(reservacion);
                }
            }

            return NotFound();
        }

        // POST: Reservaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Reservacion reservacionActualizada)
        {
            if (id != reservacionActualizada.ReservacionId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var clienteHttp = ObtenerClienteApi();

                // Enviamos la actualización mediante PUT a la API
                var respuesta = await clienteHttp.PutAsJsonAsync($"api/reservaciones/{id}", reservacionActualizada);

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }

                // Si la API rechaza la edición (ej. traslape de fechas)
                // se atrapa el error y se muestra en la vista
                string mensajeError = await respuesta.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, mensajeError);
            }

            await CargarListasDesplegables();
            return View(reservacionActualizada);
        }

        // GET: Reservaciones/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/reservaciones/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var reservacion = await respuesta.Content.ReadFromJsonAsync<Reservacion>();
                if (reservacion != null)
                {
                    return View(reservacion);
                }
            }

            return NotFound();
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.DeleteAsync($"api/reservaciones/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["MensajeExito"] = "✓ Reservación eliminada correctamente.";
            }
            else
            {
                var errorDeApi = await respuesta.Content.ReadAsStringAsync();
                TempData["MensajeError"] = errorDeApi;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Reservaciones/ReporteSemanal
        [HttpGet]
        public async Task<IActionResult> ReporteSemanal()
        {
            var clienteHttp = ObtenerClienteApi();

            // Consumimos el endpoint del servicio RESTful
            var respuesta = await clienteHttp.GetAsync("api/reservaciones/reporte-semanal");

            if (respuesta.IsSuccessStatusCode)
            {
                var reporte = await respuesta.Content.ReadFromJsonAsync<List<Reservacion>>();

                ViewData["Title"] = "Reporte Semanal (Ordenado por Monto)";
                TempData["MensajeExito"] = "✓ Mostrando el reporte de los últimos 7 días, ordenado de mayor a menor ingreso.";

                // Reutilizamos la vista Index para renderizar los resultados
                return View("Index", reporte ?? new List<Reservacion>());
            }

            TempData["MensajeError"] = "Hubo un problema al consultar el reporte semanal en la API.";
            return RedirectToAction(nameof(Index));
        }

        // --- MÉTODO AUXILIAR ---

        private async Task CargarListasDesplegables()
        {
            var clienteHttp = ObtenerClienteApi();

            try
            {
                // Traer la lista de clientes de tu API
                var clientes = await clienteHttp.GetFromJsonAsync<List<Cliente>>("api/clientes");
                // Creamos el SelectList y lo guardamos EXACTAMENTE como lo pide el HTML: ViewBag.Clientes
                ViewBag.Clientes = new SelectList(clientes, "ClienteId", "Nombre");

                //Traer la lista de habitaciones de tu API
                var habitaciones = await clienteHttp.GetFromJsonAsync<List<Habitacion>>("api/habitaciones");
                // Creamos el SelectList y lo guardamos EXACTAMENTE como lo pide el HTML: ViewBag.Habitaciones
                ViewBag.Habitaciones = new SelectList(habitaciones, "NumeroHabitacion", "NumeroHabitacion");
            }
            catch (Exception ex)
            {
                // Si la API está apagada o falla, creamos listas vacías para que el HTML NO explote
                ViewBag.Clientes = new SelectList(new List<Cliente>(), "ClienteId", "Nombre");
                ViewBag.Habitaciones = new SelectList(new List<Habitacion>(), "NumeroHabitacion", "NumeroHabitacion");
            }
        }
    }
}