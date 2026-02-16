using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace VideoGameHub.Models
{
    public class Comentario
    {
        [Key]
        public int Id { get; set; }
        public string TextoComentario { get; set; }

        [Range(1, 5, ErrorMessage = " La valoracion debe de ser entre 1 y 5")]
        public int Valoracion { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;




        [ForeignKey(nameof(Videojuego))]
        public  int VideoJuegoId { get; set; }
        public Videojuego? Videojuego { get; set; }




    }
}
