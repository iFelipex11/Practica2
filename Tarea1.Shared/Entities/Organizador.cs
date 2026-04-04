using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Organizador
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Contacto")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Contacto { get; set; } = string.Empty;

        [Display(Name = "Tipo de proyectos")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string TipoProyectos { get; set; } = string.Empty;

        [Display(Name = "Historial de impacto social")]
        [MaxLength(300, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string HistorialImpactoSocial { get; set; } = string.Empty;

        [Display(Name = "Disponibilidad de nuevos programas")]
        [MaxLength(150, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string DisponibilidadNuevosProgramas { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
    }
}
