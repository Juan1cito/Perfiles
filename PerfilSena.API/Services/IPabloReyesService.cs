using PerfilSena.API.Models;

namespace PerfilSena.API.Services
{
    public interface IJuancitoService
    {
        Task<List<Juancito>> ObtenerTodosAsync();
        Task<Juancito?> ObtenerPorIdAsync(int id);
        Task<Juancito> CrearAsync(Juancito Juancito, IFormFile? imagen);
        Task<bool> ActualizarAsync(Juancito Juancito, IFormFile? imagen);
        Task<bool> EliminarAsync(int id);
    }
}