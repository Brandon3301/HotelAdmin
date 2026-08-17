using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class HabitacionesController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public HabitacionesController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // Intermediario para usar la configuración centralizada de HttpClient
        private HttpClient ObtenerClienteApi() => _clientFactory.CreateClient("HotelAPI");

        // GET: Habitaciones
        public async Task<ActionResult> Index()
        {
            var clienteHttp = ObtenerClienteApi();

            // Consumimos el endpoint para listar todas las habitaciones de la API
            var respuesta = await clienteHttp.GetAsync("api/habitaciones");

            if (respuesta.IsSuccessStatusCode)
            {
                var habitaciones = await respuesta.Content.ReadFromJsonAsync<List<Habitacion>>();
                return View(habitaciones);
            }

            return View(new List<Habitacion>());
        }

        // GET: Habitaciones/Buscar?id=101
        public async Task<ActionResult> Buscar(string id)
        {
            List<Habitacion> resultados = new List<Habitacion>();

            if (!string.IsNullOrEmpty(id))
            {
                var clienteHttp = ObtenerClienteApi();

                // Buscamos la habitación usando su Número de Habitación como identificador
                var respuesta = await clienteHttp.GetAsync($"api/habitaciones/buscar/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    var habitacionEncontrada = await respuesta.Content.ReadFromJsonAsync<Habitacion>();
                    if (habitacionEncontrada != null)
                    {
                        resultados.Add(habitacionEncontrada);
                    }
                }
                ViewData["CriterioActual"] = id;
            }

            return View(resultados);
        }

        // GET: Habitaciones/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Habitaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Habitacion nuevaHabitacion)
        {
            try
            {
                // El ModelState evalúa automáticamente las DataAnnotations de tu modelo real
                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // Enviamos la nueva habitación serializada en JSON a la API vía POST
                    var respuesta = await clienteHttp.PostAsJsonAsync("api/habitaciones", nuevaHabitacion);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    // Si la API arroja un BadRequest (ej. número duplicado), capturamos el mensaje
                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }

                return View(nuevaHabitacion);
            }
            catch
            {
                return View(nuevaHabitacion);
            }
        }

        // GET: Habitaciones/Edit/101
        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();

            // Solicitamos a la API los datos de la habitación específica para rellenar el formulario
            var respuesta = await clienteHttp.GetAsync($"api/habitaciones/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var habitacion = await respuesta.Content.ReadFromJsonAsync<Habitacion>();
                if (habitacion != null) return View(habitacion);
            }

            return NotFound();
        }

        // POST: Habitaciones/Edit/101
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(string id, Habitacion habitacionModificada)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // Enviamos la actualización mediante PUT a la API, usando el Número de Habitación
                    var respuesta = await clienteHttp.PutAsJsonAsync($"api/habitaciones/{id}", habitacionModificada);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }
                return View(habitacionModificada);
            }
            catch
            {
                return View(habitacionModificada);
            }
        }

        // GET: Habitaciones/Delete/101
        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/habitaciones/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var habitacion = await respuesta.Content.ReadFromJsonAsync<Habitacion>();
                if (habitacion != null) return View(habitacion);
            }

            return NotFound();
        }

        // POST: Habitaciones/Delete/101
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(string id, IFormCollection collection)
        {
            try
            {
                var clienteHttp = ObtenerClienteApi();

                // Enviamos la orden de eliminación DELETE remota a la API
                var respuesta = await clienteHttp.DeleteAsync($"api/habitaciones/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["MensajeExito"] = "✓ Habitación eliminada correctamente.";
                }
                else if (respuesta.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    // Por si la API bloquea el borrado (ej. si la habitación está ocupada o reservada)
                    var errorDeApi = await respuesta.Content.ReadAsStringAsync();
                    TempData["MensajeError"] = errorDeApi;
                }
                else
                {
                    TempData["MensajeError"] = "❌ No se pudo eliminar la habitación debido a un error en el servicio backend.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
    }
}