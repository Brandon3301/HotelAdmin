using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class EmpleadosController : Controller
    {
        // 1. Inyectamos la factoría de clientes HTTP para usar el puente configurado
        private readonly IHttpClientFactory _clientFactory;

        public EmpleadosController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // Método auxiliar privado para simplificar las llamadas a la API
        private HttpClient ObtenerClienteApi() => _clientFactory.CreateClient("HotelAPI");

        // GET: Empleados
        public async Task<ActionResult> Index()
        {
            var clienteHttp = ObtenerClienteApi();

            // Consumimos el endpoint GET api/empleados de tu API FULLREST
            var respuesta = await clienteHttp.GetAsync("api/empleados");

            if (respuesta.IsSuccessStatusCode)
            {
                var empleados = await respuesta.Content.ReadFromJsonAsync<List<Empleado>>();
                return View(empleados);
            }

            return View(new List<Empleado>());
        }

        // GET: Empleados/Buscar
        public async Task<ActionResult> Buscar(string id)
        {
            List<Empleado> resultados = new List<Empleado>();

            if (!string.IsNullOrEmpty(id))
            {
                var clienteHttp = ObtenerClienteApi();

                // Consumimos el endpoint de búsqueda específica en la API (ej. api/empleados/buscar/id)
                var respuesta = await clienteHttp.GetAsync($"api/empleados/buscar/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    var empleadoEncontrado = await respuesta.Content.ReadFromJsonAsync<Empleado>();
                    if (empleadoEncontrado != null)
                    {
                        resultados.Add(empleadoEncontrado);
                    }
                }
                ViewData["CriterioActual"] = id;
            }

            return View(resultados);
        }

        // GET: Empleados/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Empleados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Empleado nuevoEmpleado)
        {
            try
            {
                // Mantenemos tus validaciones de formato e identidad en el cliente web
                if (!string.IsNullOrEmpty(nuevoEmpleado.TipoIdentificacion) && !string.IsNullOrEmpty(nuevoEmpleado.EmpleadoId))
                {
                    string tipo = nuevoEmpleado.TipoIdentificacion;
                    string id = nuevoEmpleado.EmpleadoId;

                    if (tipo == "Cedula" && !System.Text.RegularExpressions.Regex.IsMatch(id, @"^[1-9]-\d{4}-\d{4}$"))
                    {
                        ModelState.AddModelError("Identificacion", "La Cédula debe tener el formato de 11 dígitos con guiones (ej. 1-1111-0909).");
                    }
                    else if (tipo == "DIMEX" && !System.Text.RegularExpressions.Regex.IsMatch(id, @"^\d{12}$"))
                    {
                        ModelState.AddModelError("Identificacion", "El DIMEX debe contener exactamente 12 dígitos numéricos.");
                    }
                }

                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // Enviamos el objeto serializado en JSON a la API vía POST
                    var respuesta = await clienteHttp.PostAsJsonAsync("api/empleados", nuevoEmpleado);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    // Capturamos cualquier error lógico de negocio arrojado por el backend
                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }

                return View(nuevoEmpleado);
            }
            catch
            {
                return View(nuevoEmpleado);
            }
        }

        // GET: Empleados/Edit/5
        public async Task<ActionResult> Edit(string id) // Se cambió 'int' a 'string' para coincidir con la Identificación
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/empleados/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var empleado = await respuesta.Content.ReadFromJsonAsync<Empleado>();
                if (empleado != null) return View(empleado);
            }

            return NotFound();
        }

        // POST: Empleados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(string id, Empleado empleadoModificado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var clienteHttp = ObtenerClienteApi();

                    // Enviamos la actualización mediante PUT a la API
                    var respuesta = await clienteHttp.PutAsJsonAsync($"api/empleados/{id}", empleadoModificado);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    var mensajeError = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, mensajeError);
                }
                return View(empleadoModificado);
            }
            catch
            {
                return View(empleadoModificado);
            }
        }

        // GET: Empleados/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var clienteHttp = ObtenerClienteApi();
            var respuesta = await clienteHttp.GetAsync($"api/empleados/buscar/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                var empleado = await respuesta.Content.ReadFromJsonAsync<Empleado>();
                if (empleado != null) return View(empleado);
            }

            return NotFound();
        }

        // POST: Empleados/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(string id, IFormCollection collection)
        {
            try
            {
                var clienteHttp = ObtenerClienteApi();

                // Ejecutamos la petición DELETE remota
                var respuesta = await clienteHttp.DeleteAsync($"api/empleados/{id}");

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["MensajeExito"] = "✓ Empleado eliminado correctamente.";
                }
                else
                {
                    TempData["MensajeError"] = "❌ No se pudo eliminar el empleado en el servicio backend.";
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