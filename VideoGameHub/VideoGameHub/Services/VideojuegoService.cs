using VideoGameHub.Models;
using VideoGameHub.Repositories;


namespace VideoGameHub.Services
{
    public class VideojuegoService : IVideojuegoService
    {
        private readonly IVideojuegoRepository _repository;
        private readonly IDesarrolladorRepository _desarrolladorRepo;
        private readonly IFileService _fileService;

        public VideojuegoService(
          IVideojuegoRepository repository,
          IDesarrolladorRepository desarrolladorRepo,
          IFileService fileService)
        {
            _repository = repository;
            _desarrolladorRepo = desarrolladorRepo;
            _fileService = fileService;
        }

        public void ActualizarVideojuego(Videojuego videojuego)
        {
            _repository.ActualizarVideojuego(videojuego);   
        }

        public void AgregarVideojuego(Videojuego videojuego)
        {
            _repository.AgregarVideojuego(videojuego);
            
        }

        public void eliminarVideojuego(int id)
        {
            _repository.EliminarVideojuego(id);
        }

        public List<Videojuego> GetAllVideojuegos()

            => _repository.GetAllVideojuegos();

        public string GuardarImagen(IFormFile imagen)
        {
            return _fileService.GuardarArchivo(imagen);
        }

        public Videojuego? ObtenerPorId(int id)
        => _repository.ObtenerPorId(id);

        public VideojuegoViewModel ObtenerVideojuegoViewModel()
        {
            return new VideojuegoViewModel
            {
                Desarrolladores = _desarrolladorRepo.GetAllDesarrolladores()
            };
        }
    }  
}
