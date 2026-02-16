using VideoGameHub.Models;
namespace VideoGameHub.Repositories
{
    public interface IComentarioRepository
    {
           void AddComentario(Comentario comentario);

        List<Comentario> GetComentariosByVideojuegoId(int videojuegoId);

           List<Comentario> GetAllComentarios();
    }
}
