using VideoGameHub.Models;
namespace VideoGameHub.Services
{
    public interface IComentarioService
    {
        List<Comentario> GetAllComentarios();

        bool AddComentario(Comentario comentario);

        ComentarioViewModel ObtenerComentarioViewModel();


    }
}
