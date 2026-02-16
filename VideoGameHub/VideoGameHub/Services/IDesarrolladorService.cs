using VideoGameHub.Models;

namespace VideoGameHub.Services
{
    public interface IDesarrolladorService
    {
        List<Desarrollador> GetAllDesarrolladores();

        bool AddDesarrollador(Desarrollador desarrollador);
      

    }
}
