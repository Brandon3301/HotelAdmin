using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Reservacion
    {
        [Key]
        public string ReservacionId { get; set; } = Guid.NewGuid().ToString().Substring(0, 8); // Autogenerado

        [Required(ErrorMessage = "Debe asignar un cliente a la reservación.")]
        public string ClienteId { get; set; } // ID del cliente asociado

        [Required(ErrorMessage = "Debe asignar una habitación.")]
        public int NumeroHabitacion { get; set; } // ID de la habitación

        [Required(ErrorMessage = "La fecha de realización es obligatoria.")]
        public DateTime FechaRealizacion { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe indicar la fecha de inicio.")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "Debe indicar la fecha de salida.")]
        public DateTime FechaSalida { get; set; }

        // --- Campos de Cálculo ---
        public decimal TarifaPorNoche { get; set; } // Obtenido de la habitación
        public decimal TarifaTotalReservacion { get; set; } // Cálculo interno

        [Range(0, 100, ErrorMessage = "El descuento debe ser entre 0 y 100%.")]
        public decimal PorcentajeDescuento { get; set; } = 0;

        public decimal MontoTotal { get; set; } // Cálculo con IVA incluido

        [StringLength(300, ErrorMessage = "Las solicitudes especiales no pueden superar los 300 caracteres.")]
        public string SolicitudesEspeciales { get; set; }

        [Required]
        public string Estado { get; set; } = "Reservada"; 
    }
}