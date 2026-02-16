using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace VideoGameHub.Models
{
    public class Videojuego
    {
        [Key]
        public int Id { get; set; }
        public string Titulo { get; set; }
        public float Precio { get; set; }
        public string Genero { get; set; }
       
        public string Imagen { get; set; }

        [ForeignKey(nameof(Desarrollador))]
        public int DesarrolladorId { get; set; }
        public Desarrollador? Desarrollador { get; set; }

        public List<Comentario>? Comentarios { get; set; } = new();

    }
}
