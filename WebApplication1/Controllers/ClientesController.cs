using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class ClientesController : Controller
    {
        // 1. Usamos IHttpClientFactory para comunicarnos con la API
        private readonly IHttpClientFactory _clientFactory;

        public ClientesController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // Método auxiliar para obtener el cliente HTTP configurado en Program.cs
        private HttpClient ObtenerClienteApi() => _clientFactory.CreateClient("HotelAPI");

        // GET: Clientes
        public async Task<ActionResult> Index()
        {
            var clienteHttp = ObtenerClienteApi();

            // Consumimos el endpoint GET api/clientes de la API
            var respuesta = await clienteHttp.GetAsync("api/clientes");

            if (respuesta.IsSuccessStatusCode)
            {
                var clientes = await respuesta.Content.ReadFromJsonAsync<List<Cliente>>();
                return View(clientes);
            }

            return View(new List<Cliente>());
        }

        // GET: Clientes/Buscar
        public async Task<ActionResult> Buscar(string id)
        {
            List<Cliente> resultados = new List<Cliente>();

            if (!string.IsNullOrEmpty(id))
            {
                var clienteHttp = ObtenerClienteApi();

                // Consumimos el endpoint específico de búsqueda en la API (ej. api/clientes/buscar/id)
                var respuesta = await clienteHttp.GetAsync($"api/clientes/buscar/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    var clienteEncontrado = await respuesta.Content.ReadFromJsonAsync<Cliente>();
                    if (clienteEncontrado != null)
                    {
                        resultados.Add(clienteEncontrado);
                    }
                }

                ViewData["CriterioActual"] = id;
            }

            return View(resultados);
        }

        // GET: Clientes/Details/5
        public ActionResult Detail(string id)
        {
            return View();
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Cliente nuevoCliente)
        {
            try
            {
                // Mantenemos tus validaciones de formato locales en el MVC para respuesta rápida
                if (!string.IsNullOrEmpty(nuevoCliente.TipoIdentificacion) && !string.IsNullOrEmpty(nuevoCliente.ClienteId))
                {
                    string tipoIdentificacion = nuevoCliente.TipoIdentificacion;
                    string identificacion = nuevoCliente.ClienteId;

                    if (tipoIdentificacion == "Cedula" && !System.Text.RegularExpressions.Regex.IsMatch(identificacion, @"^[1-9]-\d{4}-\d{4}$"))
                    {
                        ModelState.AddModelError("Identificacion", "La Cédula debe tener el formato de 11 dígitos con guiones (ej. 1-1111-0909).");
                    }
                    else if (tipoIdentificacion == "Dimex" && !System.Text.RegularExpressions.Regex.IsMatch(identificacion, @"^\d{12}$"))
                    {
                        ModelState.AddModelError("Identificacion", "El DIMEX debe contener exactamente 12 dígitos numéricos.");
                    }
                    else if (tipoIdentificacion == "Pasaporte" && (identificacion.Length < 1 || identificacion.Length > 50))
                    {
                        ModelState.AddModelError("Identificacion", "El Pasaporte debe ser alfanumérico de 1 a 50 caracteres.");
                    }
                }

                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // Enviamos el nuevo objeto como JSON a la API por POST
                    var respuesta = await clienteHttp.PostAsJsonAsync("api/clientes", nuevoCliente);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    // Si la API devolvió algún error de negocio, lo capturamos
                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }

                return View(nuevoCliente);
            }
            catch
            {
                return View(nuevoCliente);
            }
        }

        // ==========================================
        // 👉 NUEVOS MÉTODOS EDIT IMPLEMENTADOS
        // ==========================================

        // GET: Clientes/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();

            // Reutilizamos el endpoint de buscar por ID para traernos los datos del cliente actual
            var respuesta = await clienteHttp.GetAsync($"api/clientes/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var cliente = await respuesta.Content.ReadFromJsonAsync<Cliente>();
                if (cliente != null) return View(cliente); // Retorna la vista con las cajas llenas
            }

            return NotFound();
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(string id, Cliente clienteModificado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // 🛠️ Enviamos la actualización mediante PUT a la API
                    var respuesta = await clienteHttp.PutAsJsonAsync($"api/clientes/{id}", clienteModificado);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index)); // Si la API guardó bien, volvemos al listado
                    }

                    // Si el backend rechazó la actualización (ej. rompió el Regex del backend), capturamos el error
                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }

                return View(clienteModificado); // Si el modelo no es válido, devolvemos la pantalla con los datos digitados
            }
            catch
            {
                return View(clienteModificado);
            }
        }

        // ==========================================

        // GET: Clientes/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/clientes/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var cliente = await respuesta.Content.ReadFromJsonAsync<Cliente>();
                if (cliente != null)
                {
                    return View(cliente);
                }
            }

            return NotFound();
        }

        // POST: Clientes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(string id, IFormCollection collection)
        {
            try
            {
                var clienteHttp = ObtenerClienteApi();

                // 1. Enviamos la solicitud de eliminación directa a la API por DELETE.
                var respuesta = await clienteHttp.DeleteAsync($"api/clientes/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["MensajeExito"] = "✓ Cliente eliminado correctamente.";
                }
                else if (respuesta.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorDeApi = await respuesta.Content.ReadAsStringAsync();
                    TempData["MensajeError"] = errorDeApi;
                }
                else
                {
                    TempData["MensajeError"] = "❌ No se pudo eliminar el cliente debido a un error en el servicio.";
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