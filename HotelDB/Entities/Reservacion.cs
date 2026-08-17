using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; // 👈 1. Agregamos esta librería

namespace HotelDB.Entities
{
    public class Reservacion
    {
        [Key]
        [StringLength(20)]
        public string ReservacionId { get; set; } = Guid.NewGuid().ToString().Substring (0, 8); // Llave Primaria (PK)

        // --- Llaves Foráneas (Relaciones) ---

        [Required]
        [StringLength(50)]
        public string ClienteId { get; set; } // FK hacia Cliente

        [ForeignKey("ClienteId")]
        [JsonIgnore] // Le dice a la API que no busque esto en el JSON
        public virtual Cliente? Cliente { get; set; } //  El '?' evita el error "The Cliente field is required"

        [Required]
        public int NumeroHabitacion { get; set; } // FK hacia Habitacion

        [ForeignKey("NumeroHabitacion")]
        [JsonIgnore] 
        public virtual Habitaciones? Habitacion { get; set; } 
        // --- Fechas de la Estancia ---

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaRealizacion { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaInicio { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaSalida { get; set; }

        // --- Campos de Cálculo Financiero ---

        [Column(TypeName = "decimal(18,2)")]
        public decimal TarifaPorNoche { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TarifaTotalReservacion { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PorcentajeDescuento { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotal { get; set; }

        // --- Detalles Adicionales ---

        [StringLength(300)]
        public string SolicitudesEspeciales { get; set; }

        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = "Reservada"; // "Reservada", "Cancelada", "En proceso", "Finalizada"
    }
}