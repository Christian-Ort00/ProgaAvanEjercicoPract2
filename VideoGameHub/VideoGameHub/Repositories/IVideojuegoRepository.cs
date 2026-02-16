using VideoGameHub.Models;
namespace VideoGameHub.Repositories
{
    public interface IVideojuegoRepository
    {
        List<Videojuego> GetAllVideojuegos();
        Videojuego? ObtenerPorId(int id);
         void AgregarVideojuego(Videojuego videojuego);
         void EliminarVideojuego(int id);
         void ActualizarVideojuego(Videojuego videojuego);

    }
}
