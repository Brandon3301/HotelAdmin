using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelDB.Entities
{
    
    public class Habitaciones
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Se ingresa manualmente (1-500)
        public int NumeroHabitacion { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoHabitacion { get; set; }

        public bool TvSatelital { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioPorNoche { get; set; }

        [StringLength(500)]
        public string PendientesMantenimiento { get; set; }

        // Propiedad de control de estado para la BD
        public bool Estado { get; set; } = true;
    }
}