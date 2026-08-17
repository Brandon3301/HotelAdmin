using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using HotelDB.Context;
using HotelDB.Entities;

namespace Hotel.services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        // Inyectamos la base de datos en el controlador
        private readonly HotelDBContext _context;

        public ClientesController(HotelDBContext context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDB.Entities.Cliente>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        // GET: api/Clientes/buscar/1-1111-1111
        [HttpGet("buscar/{id}")]
        public async Task<ActionResult<HotelDB.Entities.Cliente>> BuscarCliente(string id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound("No se encontró el cliente con esa Cédula.");
            }

            return Ok(cliente);
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<ActionResult<HotelDB.Entities.Cliente>> PostCliente(HotelDB.Entities.Cliente cliente)
        {
            // 1. Validar formato con el objeto HotelDB.Entities.Cliente
            string errorFormato = ValidarFormatoCliente(cliente);
            if (errorFormato != null)
            {
                return BadRequest(errorFormato);
            }

            // 2. Verificar duplicidad
            if (await _context.Clientes.AnyAsync(c => c.ClienteId == cliente.ClienteId))
            {
                return BadRequest("Ya existe este cliente.");
            }

            // 3. Guardar en SQL
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(BuscarCliente), new { id = cliente.ClienteId }, cliente);
        }

        // PUT: api/Clientes/1-1111-1111
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] HotelDB.Entities.Cliente clienteActualizado)
        {
            if (id != clienteActualizado.ClienteId)
            {
                return BadRequest("El ID de la URL no coincide con la identificación del cliente.");
            }

            string errorFormato = ValidarFormatoCliente(clienteActualizado);
            if (errorFormato != null)
            {
                return BadRequest(errorFormato);
            }

            var clienteExistente = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
            if (clienteExistente == null)
            {
                return NotFound("Cliente no encontrado.");
            }

            clienteExistente.TipoIdentificacion = clienteActualizado.TipoIdentificacion;
            clienteExistente.Nombre = clienteActualizado.Nombre;
            clienteExistente.PrimerApellido = clienteActualizado.PrimerApellido;
            clienteExistente.SegundoApellido = clienteActualizado.SegundoApellido;
            clienteExistente.FechaNacimiento = clienteActualizado.FechaNacimiento;

            await _context.SaveChangesAsync();

            return Ok(clienteExistente);
        }

        // DELETE: api/Clientes/1-1111-1111
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var clienteExistente = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
            if (clienteExistente == null)
            {
                return NotFound("Cliente no encontrado.");
            }

            bool tieneReservaciones = await _context.Reservaciones.AnyAsync(r => r.ClienteId == id);
            if (tieneReservaciones)
            {
                return BadRequest("No se puede eliminar el cliente porque tiene reservaciones asociadas en el sistema.");
            }

            _context.Clientes.Remove(clienteExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 💡 AQUÍ ESTABA EL DETALLE: El parámetro ahora es explícitamente HotelDB.Entities.Cliente
        private string ValidarFormatoCliente(HotelDB.Entities.Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) || !Regex.IsMatch(cliente.Nombre, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,50}$"))
                return "Error: El nombre debe ser alfanumérico y tener entre 3 y 50 caracteres.";

            if (string.IsNullOrWhiteSpace(cliente.PrimerApellido) || !Regex.IsMatch(cliente.PrimerApellido, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,75}$"))
                return "Error: El primer apellido debe ser alfanumérico y tener entre 3 y 75 caracteres.";

            if (string.IsNullOrWhiteSpace(cliente.SegundoApellido) || !Regex.IsMatch(cliente.SegundoApellido, @"^[a-zA-Z0-9\sñÑáéíóúÁÉÍÓÚ]{3,75}$"))
                return "Error: El segundo apellido debe ser alfanumérico y tener entre 3 y 75 caracteres.";

            string id = cliente.ClienteId ?? "";
            string tipo = (cliente.TipoIdentificacion ?? "").ToUpper();

            if (tipo == "CÉDULA" || tipo == "CEDULA")
            {
                if (!Regex.IsMatch(id, @"^\d{1}-\d{4}-\d{4}$"))
                    return "Error: La cédula debe tener 11 dígitos con guiones (ej. 1-1111-0909).";
            }
            else if (tipo == "DIMEX")
            {
                if (!Regex.IsMatch(id, @"^\d{12}$"))
                    return "Error: El DIMEX debe contener exactamente 12 dígitos numéricos.";
            }
            else if (tipo == "PASAPORTE")
            {
                if (!Regex.IsMatch(id, @"^[a-zA-Z0-9]{1,50}$"))
                    return "Error: El pasaporte debe ser alfanumérico y no exceder los 50 caracteres.";
            }
            else
            {
                return "Error: Tipo de identificación no válido.";
            }

            if (cliente.FechaNacimiento == default || cliente.FechaNacimiento > DateTime.Now)
                return "Error: La fecha de nacimiento no es válida.";

            return null;
        }
    }
}