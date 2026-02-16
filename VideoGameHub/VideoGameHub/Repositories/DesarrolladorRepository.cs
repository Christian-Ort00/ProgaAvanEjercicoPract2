using Microsoft.EntityFrameworkCore;
using VideoGameHub.Data;
using VideoGameHub.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VideoGameHub.Repositories
{
    public class DesarrolladorRepository : IDesarrolladorRepository
    {
        private readonly AppDBContext _context;

        public DesarrolladorRepository(AppDBContext context)
        {
            _context = context;
        }

        public void ActualizarDesarrollador(Desarrollador desarrollador)
        {
            
                _context.Desarrollador.Update(desarrollador);
                _context.SaveChanges();
            

        }

        public void AgregarDesarrollador(Desarrollador desarrollador)
        {
           _context.Add(desarrollador);
            _context.SaveChanges(); 
        }

        public void EliminarDesarrollador(int id)
        {
            var desarrollador = ObtenerPorId(id);
            if (desarrollador != null)
            {
                _context.Desarrollador.Remove(desarrollador);
                _context.SaveChanges();
            }

        }

        public List<Desarrollador> GetAllDesarrolladores()
        {
            return _context.Desarrollador
               .Include(v => v.Videojuegos)
               .ToList();
        }

        public Desarrollador? ObtenerPorId(int id)
            => _context.Desarrollador.Find(id);
        
    }
}
