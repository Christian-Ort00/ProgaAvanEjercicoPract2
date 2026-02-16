using System.ComponentModel.DataAnnotations;

namespace VideoGameHub.Models
{
    public class ComentarioViewModel
    {

        public string TextoComentario { get; set; }
        public int Valoracion { get; set; }

        [Required]
        public int VideoJuegoId { get; set; }

        public List<Videojuego> Videojuegos { get; set; } = new();

    }
}
