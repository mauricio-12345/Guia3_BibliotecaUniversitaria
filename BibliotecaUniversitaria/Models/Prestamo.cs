
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaUniversitaria.Models
{
    public class Prestamo : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código del lector es obligatorio.")]
        [RegularExpression(@"^[0-9]{6}$",
            ErrorMessage = "El código debe tener exactamente 6 dígitos. Ejemplo: 123456.")]
        [Display(Name = "Código del lector")]
        public string CodigoLector { get; set; } = "";

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres.")]
        [Display(Name = "Nombre del lector")]
        public string NombreLector { get; set; } = "";

        [Required(ErrorMessage = "Seleccione el tipo de lector.")]
        [RegularExpression("^(Estudiante|Docente|Externo)$",
            ErrorMessage = "Seleccione un tipo de lector válido.")]
        [Display(Name = "Tipo de lector")]
        public string TipoLector { get; set; } = "";

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        [Display(Name = "Título del libro")]
        public string Titulo { get; set; } = "";

        [Required(ErrorMessage = "El código del ejemplar es obligatorio.")]
        [RegularExpression(@"^[A-Za-z]{3}-[0-9]{4}$",
            ErrorMessage = "Formato incorrecto. Ejemplo: LIB-0042.")]
        [Display(Name = "Código del ejemplar")]
        public string CodigoEjemplar { get; set; } = "";

        [Required(ErrorMessage = "La fecha de préstamo es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de préstamo")]
        public DateTime FechaPrestamo { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha de devolución es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de devolución")]
        public DateTime FechaDevolucion { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (FechaPrestamo.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "La fecha de préstamo no puede ser futura.",
                    new[] { nameof(FechaPrestamo) });
            }

            if (FechaDevolucion.Date <= FechaPrestamo.Date)
            {
                yield return new ValidationResult(
                    "La devolución debe ser posterior al préstamo.",
                    new[] { nameof(FechaDevolucion) });

                yield break;
            }

            int plazo = TipoLector switch
            {
                "Estudiante" => 7,
                "Docente" => 15,
                "Externo" => 3,
                _ => 0
            };

            if (plazo > 0 &&
                (FechaDevolucion.Date - FechaPrestamo.Date).Days > plazo)
            {
                yield return new ValidationResult(
                    $"El plazo máximo para {TipoLector} es de {plazo} días.",
                    new[] { nameof(FechaDevolucion) });
            }
        }
    }
}
