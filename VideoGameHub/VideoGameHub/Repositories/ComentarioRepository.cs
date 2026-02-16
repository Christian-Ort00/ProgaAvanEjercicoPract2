using Microsoft.EntityFrameworkCore;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Repositories
{
    public class ComentarioRepository : IComentarioRepository

    {

        private readonly AppDBContext _context;

        public ComentarioRepository(AppDBContext context)
        {
            _context = context;
        }


        public void AddComentario(Comentario comentario)
        {
            
           comentario.Fecha = DateTime.Now;
            _context.Comentarios.Add(comentario);
            _context.SaveChanges();
        }

        public List<Comentario> GetAllComentarios()
        {
            return _context.Comentarios
                .Include(c => c.Videojuego)
                .OrderByDescending(c => c.Fecha)
                .ToList();



        }

        public List<Comentario> GetComentariosByVideojuegoId(int videojuegoId)

            => _context.Comentarios
                .Where(c => c.VideoJuegoId == videojuegoId)
                .Include(c => c.Videojuego)
                .OrderByDescending(c => c.Fecha)
                .ToList();
    }
}



