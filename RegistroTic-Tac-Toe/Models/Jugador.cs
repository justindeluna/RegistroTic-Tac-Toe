using System.ComponentModel.DataAnnotations;

namespace RegistroTic_Tac_Toe.Models
{
    public class Jugadores
    {
        [Key]
        public int JugadorId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Las partidas son obligatorias")]
        [Range(0, int.MaxValue, ErrorMessage = "Las partidas deben ser un número positivo")]
        public int Partidas { get; set; }
    }
}
