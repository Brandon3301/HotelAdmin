using HotelDB.Context;
using HotelDB.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Hotel.services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        // Inyectamos la base de datos en el controlador
        private readonly HotelDBContext _context;

        public EmpleadosController(HotelDBContext context)
        {
            _context = context;
        }
        [HttpGet]


        // GET: api/<EmpleadosController>
        //Listar empleados          
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDB.Entities.Empleado>>> GetEmpleados()
        {

            // hace que la consulta sea más eficiente y no cargue todos los datos en memoria hasta que se necesiten
            // que el codigo identifique que es un llamado a un query de entityFramework
            return await _context.Empleados.AsQueryable().ToListAsync();
        }

        // GET api/<EmpleadosController>/5
        //Buscar
        [HttpGet("buscar/{id}")]
        public async Task<ActionResult<HotelDB.Entities.Empleado>> BuscarEmpleado(string id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound();// 404 si no 
            }
            return Ok(empleado);
        }

        // POST api/<EmpleadosController>
        // nuevo empleado
        [HttpPost]
        public async Task<ActionResult<HotelDB.Entities.Empleado>> Post([FromBody] Empleado nuevoEmpleado)
        {
            // Validar formatos exigidos y campos geográficos
            string errorFormato = ValidarFormatoEmpleado(nuevoEmpleado);
            if (errorFormato != null)
            {
                
                return BadRequest(errorFormato);
            }

            //  Validar regla de negocio: que la identificación no exista ya
            bool existe = await _context.Empleados.AnyAsync(e => e.EmpleadoId == nuevoEmpleado.EmpleadoId);
            if (existe)
            {
                return BadRequest("Error: Ya existe un empleado registrado con esa identificación.");
            }

            // Si todo está perfecto, guardamos la base de datos
            _context.Empleados.Add(nuevoEmpleado);
            await _context.SaveChangesAsync();


            return CreatedAtAction(nameof(BuscarEmpleado), new { id = nuevoEmpleado.EmpleadoId }, nuevoEmpleado);
        }

        // PUT api/<EmpleadosController>/5
        // Actualizar empleado
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] Empleado empleadoActualizado)
        {

            if (id != empleadoActualizado.EmpleadoId)
            {
                return BadRequest("Error: El ID del empleado en la URL no coincide con el ID en el cuerpo de la solicitud.");
            }


            // 🛡️ 1. Validar los formatos del empleado que viene de la pantalla
            string errorFormato = ValidarFormatoEmpleado(empleadoActualizado);
            if (errorFormato != null)
            {
                return BadRequest(errorFormato);
            }

            // 2. Buscar si el empleado realmente existe en la base de datos simulada
            var empleadoExistente = await _context.Empleados.FirstOrDefaultAsync(e => e.EmpleadoId == id);
            if (empleadoExistente == null)
            {
                return NotFound("Error: Empleado no encontrado.");
            }
            // 3. Mapear datos para actualizar en SQL Server
            empleadoExistente.TipoIdentificacion = empleadoActualizado.TipoIdentificacion;
            empleadoExistente.Nombre = empleadoActualizado.Nombre;
            empleadoExistente.PrimerApellido = empleadoActualizado.PrimerApellido;
            empleadoExistente.SegundoApellido = empleadoActualizado.SegundoApellido;
            empleadoExistente.FechaNacimiento = empleadoActualizado.FechaNacimiento;

            empleadoExistente.FechaIngreso = empleadoActualizado.FechaIngreso;
            empleadoExistente.SalarioMensual = empleadoActualizado.SalarioMensual;
            empleadoExistente.Categoria = empleadoActualizado.Categoria;

            empleadoExistente.Provincia = empleadoActualizado.Provincia;
            empleadoExistente.Canton = empleadoActualizado.Canton;
            empleadoExistente.Distrito = empleadoActualizado.Distrito;
            empleadoExistente.DireccionExacta = empleadoActualizado.DireccionExacta;

            // 4. Guardar cambios en la base de datos
            await _context.SaveChangesAsync();

            return Ok(empleadoExistente); // Retornamos el empleado actualizado
        }

        // DELETE api/<EmpleadosController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var empleadoExistente = await _context.Empleados.FirstOrDefaultAsync(e => e.EmpleadoId == id);
            if (empleadoExistente == null)
            {
                return NotFound();
            }

            _context.Empleados.Remove(empleadoExistente);
            await _context.SaveChangesAsync();

            return NoContent(); // Retornamos 204 No Content para indicar que la eliminación fue exitosa
        }


        private string ValidarFormatoEmpleado(Empleado empleado) 
        {
            // 1. Validar Nombre y Apellidos (Alfanuméricos, incluyendo espacios y tildes para nombres reales)
            if (string.IsNullOrWhiteSpace(empleado.Nombre) || !Regex.IsMatch(empleado.Nombre, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,50}$"))
                return "Error: El nombre debe ser alfanumérico y tener entre 3 y 50 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.PrimerApellido) || !Regex.IsMatch(empleado.PrimerApellido, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,75}$"))
                return "Error: El primer apellido debe ser alfanumérico y tener entre 3 y 75 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.SegundoApellido) || !Regex.IsMatch(empleado.SegundoApellido, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,75}$"))
                return "Error: El segundo apellido debe ser alfanumérico y tener entre 3 y 75 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.DireccionExacta) || !Regex.IsMatch(empleado.DireccionExacta, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,150}$"))
                return "Error: La dirección exacta debe ser alfanumérica y tener entre 3 y 150 caracteres.";

            // 2. Validar Identificación según su Tipo
            string id = empleado.EmpleadoId ?? "";
            string tipo = (empleado.TipoIdentificacion ?? "").ToUpper();

            if (tipo == "CÉDULA" || tipo == "CEDULA")
            {
                if (!Regex.IsMatch(id, @"^\d{1}-\d{4}-\d{4}$"))
                    return "Error: La cédula debe tener 11 dígitos con guiones (ej. 1-1111-0909).";
            }
            else if (tipo == "DIMEX") // Ahora "Dimex" del UI se convierte en "DIMEX" y entra aquí
            {
                if (!Regex.IsMatch(id, @"^\d{12}$"))
                    return "Error: El DIMEX debe contener exactamente 12 dígitos numéricos.";
            }
            else
            {
                return "Error: Tipo de identificación no válido.";
            }

            // 3. Validar Categoría / Puesto (Validación contra lista cerrada)
            // 3. Validar Categoría / Puesto (Validación contra lista cerrada)
            var categoriasValidas = new List<string>
            {
                "Mesero", "Salonero", "Lavaplatos", "Recepcionista",
                "Administrador", "Mantenimiento", "Cocinero", "Chef",
                "Limpieza", "Cocina", "Seguridad", "Atención al Cliente", "Guía Turístico", "Encargado de Reservaciones"
            };

            if (string.IsNullOrWhiteSpace(empleado.Categoria) || !categoriasValidas.Contains(empleado.Categoria, StringComparer.OrdinalIgnoreCase))
                return "Error: La categoría seleccionada no es válida.";

            // 4. Validar Datos Geográficos 
            if (string.IsNullOrWhiteSpace(empleado.Provincia))
                return "Error: Debe seleccionar una Provincia.";

            if (string.IsNullOrWhiteSpace(empleado.Canton))
                return "Error: Debe escribir el Cantón.";

            if (string.IsNullOrWhiteSpace(empleado.Distrito))
                return "Error: Debe escribir el Distrito.";

            return null; // Si todo es válido, retornamos null
        }
    }
}
