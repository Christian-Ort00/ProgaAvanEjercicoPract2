using VideoGameHub.Models;

namespace VideoGameHub.Services
{
    public interface IVideojuegoService
    {
        List<Videojuego>  GetAllVideojuegos();

        VideojuegoViewModel ObtenerVideojuegoViewModel();

        Videojuego? ObtenerPorId(int id);
        void AgregarVideojuego(Videojuego videojuego);

        string GuardarImagen(IFormFile imagen);

        void eliminarVideojuego(int id);

        void ActualizarVideojuego(Videojuego videojuego);

    }
}
