using Microsoft.EntityFrameworkCore;
using PerfilSena.API.Data;
using PerfilSena.API.Models;

namespace PerfilSena.API.Services
{
    public class JuancitoService : IJuancitoService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<JuancitoService> _logger;

        public JuancitoService(AppDbContext context, IWebHostEnvironment env, ILogger<JuancitoService> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        public async Task<List<Juancito>> ObtenerTodosAsync()
        {
            return await _context.Juancito
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Juancito?> ObtenerPorIdAsync(int id)
        {
            return await _context.Juancito
                .Include(p => p.ComentariosEnviados)
                .Include(p => p.ComentariosRecibidos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Juancito> CrearAsync(Juancito Juancito, IFormFile? imagen)
        {
            if (imagen != null && imagen.Length > 0)
            {
                Juancito.Imagen = await GuardarImagenAsync(imagen);
            }

            _context.Juancito.Add(Juancito);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Juancito creado: {Id} - {Nombre}", Juancito.Id, Juancito.Nombre);
            return Juancito;
        }

        public async Task<bool> ActualizarAsync(Juancito Juancito, IFormFile? imagen)
        {
            var existente = await _context.Juancito.FindAsync(Juancito.Id);
            if (existente == null) return false;

            existente.Nombre = Juancito.Nombre;
            existente.Telefono = Juancito.Telefono;
            existente.Direccion = Juancito.Direccion;

            if (imagen != null && imagen.Length > 0)
            {
                if (!string.IsNullOrEmpty(existente.Imagen))
                {
                    EliminarImagenFisica(existente.Imagen);
                }
                existente.Imagen = await GuardarImagenAsync(imagen);
            }

            _context.Entry(existente).State = EntityState.Modified;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var Juancito = await _context.Juancito.FindAsync(id);
            if (Juancito == null) return false;

            if (!string.IsNullOrEmpty(Juancito.Imagen))
            {
                EliminarImagenFisica(Juancito.Imagen);
            }

            _context.Juancito.Remove(Juancito);
            return await _context.SaveChangesAsync() > 0;
        }

        private async Task<string> GuardarImagenAsync(IFormFile imagen)
        {
            var extension = Path.GetExtension(imagen.FileName);
            var fileName = $"Juancito_{Guid.NewGuid()}{extension}";
            var carpetaImg = Path.Combine(_env.WebRootPath, "img");

            if (!Directory.Exists(carpetaImg))
            {
                Directory.CreateDirectory(carpetaImg);
            }

            var filePath = Path.Combine(carpetaImg, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }

            return $"img/{fileName}";
        }

        private void EliminarImagenFisica(string rutaImagen)
        {
            try
            {
                var imagePath = Path.Combine(_env.WebRootPath, rutaImagen);
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar imagen: {RutaImagen}", rutaImagen);
            }
        }
    }
}