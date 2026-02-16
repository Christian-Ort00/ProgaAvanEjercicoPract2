using System.ComponentModel.DataAnnotations;    

namespace VideoGameHub.Models
{
    public class VideojuegoViewModel
    {

       
        public string Titulo { get; set; }
        public float Precio { get; set; }
        public string Genero { get; set; }

        public IFormFile? Imagen { get; set; }


        [Required]
        public int DesarrolladorID { get; set; }

        public List<Desarrollador> Desarrolladores { get; set; } = new();
         


    }
}
