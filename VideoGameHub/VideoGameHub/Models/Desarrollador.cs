using System.ComponentModel.DataAnnotations;
namespace VideoGameHub.Models
{
    public class Desarrollador
    {
        [Key]
        public int Id { get; set; }

        public string Nombre { get; set; } 

           public string Pais { get; set; }
    
            public string SitioWeb { get; set; }

        public List<Videojuego>? Videojuegos { get; set; } = new();

    }
}
