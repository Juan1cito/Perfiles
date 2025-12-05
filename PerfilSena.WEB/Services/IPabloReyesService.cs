using PerfilSena.WEB.Models;

namespace PerfilSena.WEB.Services
{
    public interface IJuancitoService
    {
        Task<List<juancito>> ObtenerTodosAsync();
        Task<juancito?> ObtenerPorIdAsync(int id);
        Task<juancito?> CrearAsync(juancito Juancito, byte[]? imagenBytes, string? imagenNombre);
        Task<bool> EliminarAsync(int id);
    }
}