using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelDB.Entities
{
    public class Cliente
    {
        [Key]
        [StringLength(50)]
        public string ClienteId { get; set; } // Llave Primaria (PK)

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
        [Column(TypeName = "date")] // En SQL Server se guardará limpiamente como tipo DATE (sin horas)
        public DateTime FechaNacimiento { get; set; } = DateTime.Now;
    }
}