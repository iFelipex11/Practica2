using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Voluntario
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? Nombre { get; set; }

        [Display(Name = "Nacionalidad")]
        [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? Nacionalidad { get; set; }

        [Display(Name = "Profesión")]
        [MaxLength(80, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? Profesion { get; set; }

        [Display(Name = "Idiomas")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? Idiomas { get; set; }

        [Display(Name = "Áreas de interés")]
        [MaxLength(150, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? AreasInteres { get; set; }

        [Display(Name = "Disponibilidad de tiempo")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string? DisponibilidadTiempo { get; set; }

        [JsonIgnore]
        public ICollection<Participacion> Participaciones { get; set; } = new List<Participacion>();
    }
}
