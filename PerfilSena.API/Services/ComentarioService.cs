using Microsoft.EntityFrameworkCore;
using PerfilSena.API.Data;
using PerfilSena.API.Models;

namespace PerfilSena.API.Services
{
    public class ComentarioService : IComentarioService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ComentarioService> _logger;

        public ComentarioService(AppDbContext context, ILogger<ComentarioService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Comentario>> ObtenerConversacionAsync(int JuancitoId1, int JuancitoId2)
        {
            try
            {
                var comentarios = await _context.Comentarios
                    .Include(c => c.JuancitoEmisor)
                    .Include(c => c.JuancitoReceptor)
                    .Where(c =>
                        (c.JuancitoEmisorId == JuancitoId1 && c.JuancitoReceptorId == JuancitoId2) ||
                        (c.JuancitoEmisorId == JuancitoId2 && c.JuancitoReceptorId == JuancitoId1))
                    .OrderBy(c => c.Fecha)
                    .ToListAsync();

                _logger.LogInformation("📊 Conversación: {Count} mensajes entre {Id1} y {Id2}",
                    comentarios.Count, JuancitoId1, JuancitoId2);

                return comentarios;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conversación");
                throw;
            }
        }

        public async Task<Comentario> CrearAsync(Comentario comentario)
        {
            try
            {
                comentario.Fecha = DateTime.UtcNow;

                _logger.LogInformation("💾 Guardando comentario en BD");
                _context.Comentarios.Add(comentario);
                await _context.SaveChangesAsync();

                // Cargar las relaciones
                await _context.Entry(comentario)
                    .Reference(c => c.JuancitoEmisor)
                    .LoadAsync();
                await _context.Entry(comentario)
                    .Reference(c => c.JuancitoReceptor)
                    .LoadAsync();

                _logger.LogInformation("✅ Comentario guardado: ID={Id}, De={Emisor}, Para={Receptor}",
                    comentario.Id, comentario.JuancitoEmisorId, comentario.JuancitoReceptorId);

                return comentario;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear comentario");
                throw;
            }
        }

        public async Task<List<Comentario>> ObtenerPorJuancitoAsync(int JuancitoId)
        {
            return await _context.Comentarios
                .Include(c => c.JuancitoEmisor)
                .Include(c => c.JuancitoReceptor)
                .Where(c => c.JuancitoEmisorId == JuancitoId || c.JuancitoReceptorId == JuancitoId)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }
    }
}