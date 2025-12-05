using PerfilSena.WEB.Models;

namespace PerfilSena.WEB.Services
{
    public interface IComentarioService
    {
        Task<List<Comentario>> ObtenerConversacionAsync(int JuancitoId1, int JuancitoId2);
        Task<Comentario?> EnviarComentarioAsync(Comentario comentario);
    }
}