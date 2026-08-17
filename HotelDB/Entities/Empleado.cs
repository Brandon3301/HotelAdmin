using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelDB.Entities
{
    public class Empleado
    {
        [Key]
        [StringLength(50)]
        public string EmpleadoId { get; set; } // Llave Primaria (PK)

        [Required]
        [StringLength(20)]
        public string TipoIdentificacion { get; set; } // "Cedula", "Dimex" o "Pasaporte"

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(75)]
        public string PrimerApellido { get; set; }

        [Required]
        [StringLength(75)]
        public string SegundoApellido { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaNacimiento { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 5000000)]
        public decimal SalarioMensual { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Categoria { get; set; }

        // --- Datos Geográficos ---

        [Required]
        [StringLength(50)]
        public string Provincia { get; set; }

        [Required]
        [StringLength(50)]
        public string Canton { get; set; }

        [Required]
        [StringLength(50)]
        public string Distrito { get; set; }

        [Required]
        [StringLength(300)]
        public string DireccionExacta { get; set; }
    }
}