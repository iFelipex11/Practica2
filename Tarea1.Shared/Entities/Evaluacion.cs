using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Evaluacion
    {
        public int Id { get; set; }

        [Display(Name = "Calificación")]
        [Range(1, 5, ErrorMessage = "La {0} debe estar entre 1 y 5.")]
        public int Calificacion { get; set; }

        [Display(Name = "Comentario")]
        [MaxLength(300, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Comentario { get; set; } = string.Empty;

        [Display(Name = "Tipo de evaluador")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string TipoEvaluador { get; set; } = string.Empty;

        public int ProyectoId { get; set; }

        [JsonIgnore]
        public Proyecto? Proyecto { get; set; }
    }
}
