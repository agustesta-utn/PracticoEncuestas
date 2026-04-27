using System.ComponentModel.DataAnnotations;

namespace PracticoParcial2.Models
{
    public class Voto
    {
        public int ID { get; set; }

        [Required(ErrorMessage ="Debe seleccionar el dia.")]
        public string DiaSeleccionado { get; set; }

        public int AlumnoID { get; set; }

        public Alumno Alumno { get; set; }
    }
}
