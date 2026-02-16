using VideoGameHub.Models;

namespace VideoGameHub.Repositories
{
    public interface IDesarrolladorRepository
    {
        public void AgregarDesarrollador(Desarrollador desarrollador);

        public List<Desarrollador> GetAllDesarrolladores();

        public void EliminarDesarrollador(int id);

        public void ActualizarDesarrollador(Desarrollador desarrollador);

        public Desarrollador? ObtenerPorId(int id);
    }
}
