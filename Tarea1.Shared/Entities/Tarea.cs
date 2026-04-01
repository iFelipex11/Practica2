using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Tarea
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Nombre { get; set; }

        [Display(Name = "Detalle")]
        [MaxLength(250, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Detalle { get; set; }

        [Display(Name = "Tiempo")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Tiempo { get; set; }

        [Display(Name = "Lugar")]
        [MaxLength(150, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Lugar { get; set; }

        [Display(Name = "Responsable asignado")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string ResponsableAsignado { get; set; }

        public int ProyectoId { get; set; }

        [JsonIgnore]
        public Proyecto Proyecto { get; set; }
    }
}
