using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Habitacion
    {
        // El usuario ingresa manualmente la habitación (Rango estricto 1-500)
        [Required(ErrorMessage = "El número de habitación es obligatorio.")]
        [Range(1, 500, ErrorMessage = "El número de habitación debe estar entre 1 y 500.")]
        public int NumeroHabitacion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría como guía.")]
        public string TipoHabitacion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar si desea TV Satelital en la habitación.")]
        public bool TvSatelital { get; set; }

        // El usuario ingresa la tarifa manualmente y la API la validará matemáticamente
        [Required(ErrorMessage = "El precio por noche es obligatorio.")]
        [Range(0.01, 10000, ErrorMessage = "Debe ingresar un precio válido mayor a 0.")]
        public decimal PrecioPorNoche { get; set; }

        [StringLength(500, ErrorMessage = "Los detalles de mantenimiento no pueden superar los 500 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ .,-]+$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
        public string PendientesMantenimiento { get; set; }
    }
}