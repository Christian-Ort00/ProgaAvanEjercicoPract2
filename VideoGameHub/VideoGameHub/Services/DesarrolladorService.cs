using VideoGameHub.Models;
using VideoGameHub.Repositories;

namespace VideoGameHub.Services
{
    public class DesarrolladorService : IDesarrolladorService

    {

        private readonly IDesarrolladorRepository _repository;


        public DesarrolladorService(IDesarrolladorRepository repository)
        {
            _repository = repository;
        }
        public bool AddDesarrollador(Desarrollador desarrollador)
        {
            _repository.AgregarDesarrollador(desarrollador);
            return true;
        }

        public List<Desarrollador> GetAllDesarrolladores()
        => _repository.GetAllDesarrolladores();
    }
}
