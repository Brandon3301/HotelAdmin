using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Empleado
    {
        [Required(ErrorMessage = "Debe de seleccionar el tipo de identificacion")]
        public string TipoIdentificacion { get; set; }

        [Required(ErrorMessage = "La identificación es obligatoria.")]
        public string EmpleadoId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El nombre debe ser alfanumérico.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El primer apellido debe tener entre 3 y 75 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El primer apellido debe ser alfanumérico.")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "El segundo apellido es obligatorio.")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El primer segundo debe tener entre 3 y 75 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El primer apellido debe ser alfanumérico.")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El salario mensual es obligatorio.")]
        [Range(0, 5000000, ErrorMessage = "El salario debe estar entre 0 y 5,000,000 de colones.")]
        public decimal SalarioMensual { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar una categoría de puesto.")]
        public string Categoria { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una Provincia")]
        public string Provincia { get; set; }

        [Required(ErrorMessage = "Debe escribir su Canton")]
        public string Canton { get; set; }
        [Required(ErrorMessage = "Debe escribir su Distrito")]
        public string Distrito { get; set; }

        [Required(ErrorMessage = "Debe escribir la dirección exacta.")]
        public string DireccionExacta { get; set; }

    }
}
