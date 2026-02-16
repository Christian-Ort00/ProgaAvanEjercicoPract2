using Microsoft.EntityFrameworkCore;
using VideoGameHub.Models;

namespace VideoGameHub.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<Models.Videojuego> Videojuegos { get; set; }
        public DbSet<Models.Comentario> Comentarios { get; set; }
        public DbSet<Models.Desarrollador> Desarrollador { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Videojuego)
                .WithMany(v => v.Comentarios)
                .HasForeignKey(c => c.VideoJuegoId);

            modelBuilder.Entity<Videojuego>()
                .HasOne(v => v.Desarrollador)
                .WithMany(d => d.Videojuegos)
                .HasForeignKey(v => v.DesarrolladorId);

        }
    }
}
