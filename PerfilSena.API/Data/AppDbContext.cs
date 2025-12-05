using Microsoft.EntityFrameworkCore;
using PerfilSena.API.Models;

namespace PerfilSena.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Juancito> Juancito { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relación de Comentario 
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.JuancitoEmisor)
                .WithMany(p => p.ComentariosEnviados)
                .HasForeignKey(c => c.JuancitoEmisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar relación de Comentario 
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.JuancitoReceptor)
                .WithMany(p => p.ComentariosRecibidos)
                .HasForeignKey(c => c.JuancitoReceptorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices para mejorar rendimiento
            modelBuilder.Entity<Comentario>()
                .HasIndex(c => new { c.JuancitoEmisorId, c.JuancitoReceptorId });

            modelBuilder.Entity<Juancito>()
                .HasIndex(p => p.Nombre);
        }
    }
}