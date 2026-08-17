using System.ComponentModel.DataAnnotations;
using System;

namespace WebApplication.Models
{
    public class Cliente
    {
        [Required(ErrorMessage = "Debe seleccionar el tipo de identificación.")]
        // se guia al usuario en para que no el textbox no tenga que adivinar cual tipo de cedula se esta usando 
        public string TipoIdentificacion { get; set; } // Guardará: "Cedula", "Dimex" o "Pasaporte"

        // Propiedades de la clase (los campos que guardaremos)
        [Required(ErrorMessage = "El ID es obligatorio")]
        //se valida en UI
        [StringLength(20, MinimumLength = 5, ErrorMessage = "La identificación debe tener entre 5 y 20 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9\-]+$", ErrorMessage = "La identificación solo puede contener letras, números y guiones.")]
        public string ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El nombre debe ser alfanumérico.")]

        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El primer apellido debe tener entre 3 y 75 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El primer apellido debe ser alfanumérico.")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "El segundo apellido es obligatorio")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El segundo apellido debe tener entre 3 y 75 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El segundo apellido debe ser alfanumérico.")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es Obligatoria")]
        [DataType(DataType.Date)]

        //https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.displayformatattribute.applyformatineditmode?view=net-10.0
        public DateTime FechaNacimiento { get; set; } = DateTime.Now;


    }
}
