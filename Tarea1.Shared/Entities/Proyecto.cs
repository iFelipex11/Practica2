using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Proyecto
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Nombre { get; set; }

        [Display(Name = "Categoría")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Categoria { get; set; }

        [Display(Name = "Ubicación geográfica")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string UbicacionGeografica { get; set; }

        [Display(Name = "Duración estimada en días")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1, 5000, ErrorMessage = "El campo {0} debe ser mayor que 0.")]
        public int DuracionEstimadaDias { get; set; }

        [Display(Name = "Edad mínima")]
        [Range(0, 120, ErrorMessage = "El campo {0} debe estar entre 0 y 120.")]
        public int EdadMinima { get; set; }

        [Display(Name = "Habilidades requeridas")]
        [MaxLength(200, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string HabilidadesRequeridas { get; set; }

        [Display(Name = "Disponibilidad mínima")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string DisponibilidadMinima { get; set; }

        [Display(Name = "Responsable del proyecto")]
        [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string ResponsableProyecto { get; set; }

        public int OrganizadorId { get; set; }

        [JsonIgnore]
        public Organizador Organizador { get; set; }

        public ICollection<Tarea> Tareas { get; set; }
        public ICollection<Participacion> Participaciones { get; set; }
        public ICollection<Evaluacion> Evaluaciones { get; set; }
    }
}
