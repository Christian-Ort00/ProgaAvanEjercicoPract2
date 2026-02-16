using VideoGameHub.Models;
using VideoGameHub.Data;
using VideoGameHub.Repositories;
using System;

namespace VideoGameHub.Services
{
    public class ComentarioService : IComentarioService
    {
        private readonly IComentarioRepository _Repository;
        private readonly IVideojuegoRepository _videojuegoRepository;

        public ComentarioService(IComentarioRepository Repository, IVideojuegoRepository VideojuegoRepository)
        {
            _Repository = Repository;
            _videojuegoRepository =VideojuegoRepository;
        }

        public bool AddComentario(Comentario comentario)
        {
            _Repository.AddComentario(comentario);
            return true;
        }

        public List<Comentario> GetAllComentarios()
        
           => _Repository.GetAllComentarios();

        public ComentarioViewModel ObtenerComentarioViewModel()
        {
            return new ComentarioViewModel
            {
                Videojuegos = _videojuegoRepository.GetAllVideojuegos()
            };
        }
    }
}
