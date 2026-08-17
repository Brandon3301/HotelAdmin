using HotelDB.Context;
using Microsoft.AspNetCore.Mvc;
using HotelDB.Entities;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Hotel.services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitacionesController : ControllerBase
    {
        // Base de datos
        private readonly HotelDBContext _context;

        public HabitacionesController(HotelDBContext context)
        {
            _context = context;
        }

        // GET: api/<HabitacionesController> 
        // Listar habitaciones          
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDB.Entities.Habitaciones>>> Get()
        {
            return await _context.Habitaciones.ToListAsync();
        }

        // GET api/<HabitacionesController>/buscar/5
        // Buscar
        [HttpGet("buscar/{id}")]
        public async Task<ActionResult<HotelDB.Entities.Habitaciones>> Getbyid(int id)
        {

            var habitacion = await _context.Habitaciones.FindAsync(id);
            if (habitacion == null)
            {
                return NotFound(); // 404 si no la encuentra
            }
            return Ok(habitacion);
        }

        // POST api/<HabitacionesController>
        // Nueva habitacion
        [HttpPost]
        public async Task<ActionResult<HotelDB.Entities.Habitaciones>> PostHabitacion(HotelDB.Entities.Habitaciones habitacion)
        {

            //validar reglas de negocio
            string errorValidacion = ValidarReglasHabitacion(habitacion.NumeroHabitacion, habitacion.PrecioPorNoche);
            if (errorValidacion != null)
            {
                return BadRequest(errorValidacion);
            }

            //validamos si existe la habitacion en la base de datos
            if (await _context.Habitaciones.AnyAsync(h => h.NumeroHabitacion == habitacion.NumeroHabitacion))
            {
                return BadRequest("Error: La habitación ya se encuentra registrada en el sistema.");
            }

            
            habitacion.TipoHabitacion = AsignarCategoria(habitacion.NumeroHabitacion);

            _context.Habitaciones.Add(habitacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Getbyid), new { id = habitacion.NumeroHabitacion }, habitacion);
        }

        // PUT api/<HabitacionesController>/5
        // Actualizar habitacion
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Habitaciones habitacionActualizada)
        {
            // 1. Buscar la habitación en la memoria
            var habitacionExistente = await _context.Habitaciones.FirstOrDefaultAsync(h => h.NumeroHabitacion == id);
            if (habitacionExistente == null)
            {
                return NotFound();
            }

            // 2. Validar reglas matemáticas antes de actualizar
            string errorValidacion = ValidarReglasHabitacion(habitacionActualizada.NumeroHabitacion, habitacionActualizada.PrecioPorNoche);
            if (errorValidacion != null)
            {
                return BadRequest(errorValidacion);
            }

            // 3. Mapear datos campo por campo
            habitacionExistente.NumeroHabitacion = habitacionActualizada.NumeroHabitacion;
            habitacionExistente.PrecioPorNoche = habitacionActualizada.PrecioPorNoche;
            habitacionExistente.TvSatelital = habitacionActualizada.TvSatelital;
            habitacionExistente.PendientesMantenimiento = habitacionActualizada.PendientesMantenimiento;

            // Reasignar la categoría por si el usuario le cambió el número de habitación
            habitacionExistente.TipoHabitacion = AsignarCategoria(habitacionActualizada.NumeroHabitacion);

            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content para indicar actualización exitosa
        }

        // DELETE api/<HabitacionesController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var habitacionExistente = await _context.Habitaciones.FirstOrDefaultAsync(h => h.NumeroHabitacion == id);
            if (habitacionExistente == null)
            {
                return NotFound();
            }

            // Validar que la habitación no tenga reservaciones registradas
            bool tieneReservaciones = await _context.Reservaciones.AnyAsync(r => r.NumeroHabitacion== id);
            if (tieneReservaciones)
            {
                // Devolvemos un 400 BadRequest con el mensaje claro para la interfaz
                return BadRequest("No se puede eliminar la habitación porque cuenta con reservaciones registradas.");
            }

            _context.Habitaciones.Remove(habitacionExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // --- MÉTODOS PRIVADOS DE LÓGICA DE NEGOCIO ---

        private string ValidarReglasHabitacion(int numeroHabitacion, decimal precioPorNoche)
        {
            //  Habitaciones 1 al 250 (Rango de precio: $50 - $399)
            if (numeroHabitacion >= 1 && numeroHabitacion <= 250)
            {
                if (precioPorNoche < 50m || precioPorNoche > 399m)
                    return "Error: Las habitaciones del 1 al 250 (Jr Start) deben tener un precio entre $50 y $399.";
            }
           
            else if (numeroHabitacion >= 251 && numeroHabitacion <= 450)
            {
                if (precioPorNoche < 400m || precioPorNoche > 599m)
                    return "Error: Las habitaciones del 251 al 450 (Vista al Mar) deben tener un precio entre $400 y $599.";
            }
       
            else if (numeroHabitacion >= 451 && numeroHabitacion <= 500)
            {
                if (precioPorNoche < 600m || precioPorNoche > 800m)
                    return "Error: Las habitaciones del 451 al 500 (Master Start) deben tener un precio entre $600 y $800.";
            }
            else
            {
                return "Error: El número de habitación debe estar entre 1 y 500.";
            }

            return null; // Si pasa todo, retorna null
        }

        private string AsignarCategoria(int numeroHabitacion)
        {
            if (numeroHabitacion >= 1 && numeroHabitacion <= 250) return "Jr Start";
            if (numeroHabitacion >= 251 && numeroHabitacion <= 450) return "Vista al Mar";
            if (numeroHabitacion >= 451 && numeroHabitacion <= 500) return "Master Start";
            return "No Definida";
        }
    }
}