using System.ComponentModel.DataAnnotations;

namespace PerfilSena.API.Models
{
    public class Comentario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Contenido { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public int JuancitoEmisorId { get; set; }
        public Juancito JuancitoEmisor { get; set; } = null!;

        public int JuancitoReceptorId { get; set; }
        public Juancito JuancitoReceptor { get; set; } = null!;
    }
}