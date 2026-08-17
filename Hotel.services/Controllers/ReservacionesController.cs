using HotelDB.Context;
using HotelDB.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
namespace Hotel.services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservacionesController : ControllerBase
    {
        private readonly HotelDBContext _context;

        public ReservacionesController(HotelDBContext context)
        {
            _context = context;
        }

        // GET: api/<ReservacionesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDB.Entities.Reservacion>>> Get()
        {
            return await _context.Reservaciones.ToListAsync();
        }

        // GET api/<ReservacionesController>/buscar/5
        [HttpGet("buscar/{id}")]
        public async Task<ActionResult<HotelDB.Entities.Reservacion>> GetById(string id)
        {
            var reservacion = await _context.Reservaciones.FirstOrDefaultAsync(r => r.ReservacionId == id);
            if (reservacion == null)
            {
                return NotFound();
            }
            return Ok(reservacion);
        }

        // POST api/<ReservacionesController>
        [HttpPost]
        public async Task<ActionResult<HotelDB.Entities.Reservacion>> Post([FromBody] Reservacion nuevaReservacion)
        {
            // Pasamos toda la data por el validador 
            string errorValidacion = ValidarCamposReservacion(nuevaReservacion);
            if (errorValidacion != null)
            {
                return BadRequest(errorValidacion); // Rechazamos inmediatamente si hay error
            }

            var habitacion = await _context.Habitaciones.FirstOrDefaultAsync(h => h.NumeroHabitacion == nuevaReservacion.NumeroHabitacion);

            CalcularTotales(nuevaReservacion, habitacion.PrecioPorNoche);

            _context.Reservaciones.Add(nuevaReservacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = nuevaReservacion.ReservacionId }, nuevaReservacion);
        }

        // PUT api/<ReservacionesController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] Reservacion reservacionActualizada)
        {
            var reservacionExistente = await _context.Reservaciones.FindAsync(id);
            if (reservacionExistente == null)
            {
                return NotFound();
            }

            // 1. Pasamos la data por el filtro, enviando el ID actual para que ignore sus propias fechas
            string errorValidacion = ValidarCamposReservacion(reservacionActualizada, id);
            if (errorValidacion != null)
            {
                return BadRequest(errorValidacion);
            }

            // 2. Buscar precio de la habitación
            var habitacion = await _context.Habitaciones.FirstOrDefaultAsync(h => h.NumeroHabitacion == reservacionActualizada.NumeroHabitacion);

            // 3. Re-calcular totales en caso de que hayan cambiado las fechas o el descuento
            CalcularTotales(reservacionActualizada, habitacion.PrecioPorNoche);

            // 4. Mapear datos
            reservacionExistente.ClienteId = reservacionActualizada.ClienteId;
            reservacionExistente.NumeroHabitacion = reservacionActualizada.NumeroHabitacion;
            reservacionExistente.FechaRealizacion = reservacionActualizada.FechaRealizacion;
            reservacionExistente.FechaInicio = reservacionActualizada.FechaInicio;
            reservacionExistente.FechaSalida = reservacionActualizada.FechaSalida;
            reservacionExistente.PorcentajeDescuento = reservacionActualizada.PorcentajeDescuento;
            reservacionExistente.SolicitudesEspeciales = reservacionActualizada.SolicitudesEspeciales;
            reservacionExistente.Estado = reservacionActualizada.Estado;
            reservacionExistente.TarifaPorNoche = reservacionActualizada.TarifaPorNoche;
            reservacionExistente.TarifaTotalReservacion = reservacionActualizada.TarifaTotalReservacion;
            reservacionExistente.MontoTotal = reservacionActualizada.MontoTotal;

            return NoContent();
        }

        // DELETE api/<ReservacionesController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var reservacionExistente = await _context.Reservaciones.FindAsync(id);
            if (reservacionExistente == null)
            {
                return NotFound();
            }

            _context.Reservaciones.Remove(reservacionExistente);
            await _context.SaveChangesAsync();

            return NoContent();

        }

        //Reporte semanal de reservaciones, ordenadas por Monto Total de Mayor a Menor
        //GET api/<ReservacionesController>/reporte-semanal
        [HttpGet("reporte-semanal")]
        public async Task<ActionResult<IEnumerable<HotelDB.Entities.Reservacion>>> ObtenerReporteSemanal()
        {
            // Trae las reservaciones de los últimos 7 días, ordenadas por Monto Total de Mayor a Menor
            var fechaHaceUnaSemana = DateTime.Now.AddDays(-7);

            var reporte = await _context.Reservaciones
                .Where(r => r.FechaRealizacion >= fechaHaceUnaSemana)
                .OrderByDescending(r => r.MontoTotal) 
                .ToListAsync();

            return Ok(reporte);
        }



        // --- MÉTODOS PRIVADOS----
        /// 
        /// Motor de cálculo según las reglas de negocio
        /// 
        private void CalcularTotales(Reservacion reservacion, decimal tarifaHabitacion)
        {
            reservacion.TarifaPorNoche = tarifaHabitacion;

            // Calcular cantidad de noches
            int cantidadNoches = (reservacion.FechaSalida - reservacion.FechaInicio).Days;
            if (cantidadNoches <= 0) cantidadNoches = 1; // Seguridad mínima

            // Tarifa Total = Precio Noche * Noches
            reservacion.TarifaTotalReservacion = tarifaHabitacion * cantidadNoches;

            // Descuento = (Porcentaje / 100) * Tarifa Total
            decimal montoDescuento = reservacion.TarifaTotalReservacion * (reservacion.PorcentajeDescuento / 100m);

            // Subtotal (Tarifa con descuento aplicado)
            decimal subtotal = reservacion.TarifaTotalReservacion - montoDescuento;

            // Monto Total = Subtotal + 13% de IVA
            decimal montoIva = subtotal * 0.13m;
            reservacion.MontoTotal = subtotal + montoIva;
        }

        /// 
        /// Filtro de seguridad que valida integridad de datos, existencias y disponibilidad.
        /// Retorna un mensaje de error si algo falla, o 'null' si todo está perfecto.
        /// 
        private string ValidarCamposReservacion(Reservacion res, string idReservacionActual = null)
        {
            // 1. Validaciones básicas de campos
            if (string.IsNullOrWhiteSpace(res.ClienteId))
                return "Error: El ID del cliente es obligatorio.";

            if (res.NumeroHabitacion <= 0)
                return "Error: Debe seleccionar un número de habitación válido.";

            // 2. Lógica de fechas
            if (res.FechaSalida <= res.FechaInicio)
                return "Error: La fecha de salida (Check-out) debe ser mayor a la fecha de entrada (Check-in).";

            // 3. Reglas de negocio (Descuentos)
            if (res.PorcentajeDescuento < 0 || res.PorcentajeDescuento > 100)
                return "Error: El porcentaje de descuento debe estar entre 0 y 100.";

            // 4. Integridad Referencial (Validar que existan en la BD)
            if (!_context.Clientes.Any(c => c.ClienteId == res.ClienteId))
                return "Error: El cliente seleccionado no se encuentra registrado en el sistema.";

            if (!_context.Habitaciones.Any(h => h.NumeroHabitacion == res.NumeroHabitacion))
                return "Error: La habitación seleccionada no existe en el sistema.";

            // 5. Traslapes (Llamamos al método que ya teníamos)
            if (!EsHabitacionDisponible(res.NumeroHabitacion, res.FechaInicio, res.FechaSalida, idReservacionActual))
                return "Error: La habitación ya se encuentra reservada o se traslapa con otra reserva en esas fechas.";

            // Si el código llega hasta aquí, significa que sobrevivió a todas las validaciones
            return null;
        }
        /// 
        /// Lógica de traslape: Una habitación no está disponible si ya existe una reservación activa 
        /// donde la fecha de inicio es menor a la salida solicitada Y la fecha de salida es mayor a la entrada solicitada.
        /// 
        private bool EsHabitacionDisponible(int habitacionId, DateTime inicio, DateTime salida, string reservacionIdIgnorar = null)
        {
            return !_context.Reservaciones.Any(r =>
                r.NumeroHabitacion == habitacionId &&
                r.Estado != "Cancelada" && // Las canceladas no ocupan espacio
                r.ReservacionId != reservacionIdIgnorar && // Ignorar la propia reservación al actualizar
                r.FechaInicio < salida &&
                r.FechaSalida > inicio
            );
        }
    }
}