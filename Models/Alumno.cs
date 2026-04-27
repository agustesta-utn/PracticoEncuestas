using System.ComponentModel.DataAnnotations;

namespace PracticoParcial2.Models
{
    public class Alumno
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "El legajo es obligatorio.")]
        public int Legajo { get; set; }

        [Required(ErrorMessage =("El nombre es obvligatorio."))]
        public string Nombre { get; set; }

        public List<Voto> Votos { get; set; } = new();
    }
}
