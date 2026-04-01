using Microsoft.EntityFrameworkCore;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Organizador> Organizadores { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Voluntario> Voluntarios { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Participacion> Participaciones { get; set; }
        public DbSet<Evaluacion> Evaluaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Organizador>()
                .HasMany(o => o.Proyectos)
                .WithOne(p => p.Organizador)
                .HasForeignKey(p => p.OrganizadorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Proyecto>()
                .HasMany(p => p.Tareas)
                .WithOne(t => t.Proyecto)
                .HasForeignKey(t => t.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Proyecto>()
                .HasMany(p => p.Participaciones)
                .WithOne(pa => pa.Proyecto)
                .HasForeignKey(pa => pa.ProyectoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Voluntario>()
                .HasMany(v => v.Participaciones)
                .WithOne(pa => pa.Voluntario)
                .HasForeignKey(pa => pa.VoluntarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Proyecto>()
                .HasMany(p => p.Evaluaciones)
                .WithOne(e => e.Proyecto)
                .HasForeignKey(e => e.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
