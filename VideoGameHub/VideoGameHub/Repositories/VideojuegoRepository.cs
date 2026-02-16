using Microsoft.EntityFrameworkCore;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Repositories
{
    public class VideojuegoRepository : IVideojuegoRepository
    {
        private readonly AppDBContext _context;

        public VideojuegoRepository(AppDBContext context)
        {
            _context = context;
        }
        public void ActualizarVideojuego(Videojuego videojuego)
        {
            _context.Videojuegos.Update(videojuego);
                _context.SaveChanges();
        }

        public void AgregarVideojuego(Videojuego videojuego)
        {
          
           _context.Videojuegos.Add(videojuego);
            _context.SaveChanges();

        }

        public void EliminarVideojuego(int id)
        {
            var videojuego = ObtenerPorId(id);
            if (videojuego != null)
            {
                _context.Videojuegos.Remove(videojuego);
                _context.SaveChanges();
            }
        }

        public List<Videojuego> GetAllVideojuegos() 
            => _context.Videojuegos
                .OrderBy(v => v.Titulo)
            .Include(v => v.Desarrollador)

                .ToList();
        

        public Videojuego? ObtenerPorId(int id)
        => _context.Videojuegos.Find(id);
    }
}
