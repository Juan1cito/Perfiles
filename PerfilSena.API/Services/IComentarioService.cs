using PerfilSena.API.Models;

namespace PerfilSena.API.Services
{
    public interface IComentarioService
    {
        Task<List<Comentario>> ObtenerConversacionAsync(int JuancitoId1, int JuancitoId2);
        Task<Comentario> CrearAsync(Comentario comentario);
        Task<List<Comentario>> ObtenerPorJuancitoAsync(int JuancitoId);
    }
}