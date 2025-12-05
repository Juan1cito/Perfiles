using Microsoft.AspNetCore.Mvc;
using PerfilSena.API.Models;
using PerfilSena.API.Services;

namespace PerfilSena.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JuancitoController : ControllerBase
    {
        private readonly IJuancitoService _service;
        private readonly ILogger<JuancitoController> _logger;

        public JuancitoController(IJuancitoService service, ILogger<JuancitoController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/Juancito
        [HttpGet]
        public async Task<ActionResult<List<Juancito>>> GetAll()
        {
            try
            {
                var perfiles = await _service.ObtenerTodosAsync();
                return Ok(perfiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener perfiles");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Juancito/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Juancito>> GetById(int id)
        {
            try
            {
                var Juancito = await _service.ObtenerPorIdAsync(id);
                if (Juancito == null)
                    return NotFound($"Juancito con ID {id} no encontrado");

                return Ok(Juancito);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener perfil {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Juancito
        [HttpPost]
        public async Task<ActionResult<Juancito>> Create([FromForm] string nombre,
                                                             [FromForm] string telefono,
                                                             [FromForm] string direccion,
                                                             IFormFile? imagen)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                    return BadRequest("El nombre es requerido");

                var Juancito = new Juancito
                {
                    Nombre = nombre.Trim(),
                    Telefono = telefono?.Trim() ?? string.Empty,
                    Direccion = direccion?.Trim() ?? string.Empty
                };

                var created = await _service.CrearAsync(Juancito, imagen);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear perfil");
                return StatusCode(500, "Error al crear el perfil");
            }
        }

        // PUT: api/Juancito/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id,
                                               [FromForm] string nombre,
                                               [FromForm] string telefono,
                                               [FromForm] string direccion,
                                               IFormFile? imagen)
        {
            try
            {
                var Juancito = new Juancito
                {
                    Id = id,
                    Nombre = nombre.Trim(),
                    Telefono = telefono?.Trim() ?? string.Empty,
                    Direccion = direccion?.Trim() ?? string.Empty
                };

                var result = await _service.ActualizarAsync(Juancito, imagen);
                if (!result)
                    return NotFound($"Juancito con ID {id} no encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar perfil {Id}", id);
                return StatusCode(500, "Error al actualizar el perfil");
            }
        }

        // DELETE: api/Juancito/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.EliminarAsync(id);
                if (!result)
                    return NotFound($"Juancito con ID {id} no encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar perfil {Id}", id);
                return StatusCode(500, "Error al eliminar el perfil");
            }
        }
    }
}