using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Tarea1.Shared.Entities
{
    public class Participacion
    {
        public int Id { get; set; }

        public int VoluntarioId { get; set; }

        [JsonIgnore]
        public Voluntario Voluntario { get; set; }

        public int ProyectoId { get; set; }

        [JsonIgnore]
        public Proyecto Proyecto { get; set; }

        [Display(Name = "Horas realizadas")]
        [Range(0, 100000, ErrorMessage = "El campo {0} no puede ser negativo.")]
        public int HorasRealizadas { get; set; }

        [Display(Name = "Actividades realizadas")]
        [MaxLength(250, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string ActividadesRealizadas { get; set; }
    }
}
