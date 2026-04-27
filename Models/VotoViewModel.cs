using System.ComponentModel.DataAnnotations;

namespace PracticoParcial2.Models
{
    public class VotoViewModel
    {
        [Required(ErrorMessage = "El legajo es obligatorio.")]
        public int Legajo { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el día.")]
        public string DiaSeleccionado { get; set; }
    }
}
