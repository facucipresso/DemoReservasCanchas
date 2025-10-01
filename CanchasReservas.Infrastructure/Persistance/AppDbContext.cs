using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CanchasReservas.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CanchasReservas.Infrastructure.Persistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Estos dbsets, son las tablas que voy a mapear
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Complejo> Complejos { get; set; }
        public DbSet<Cancha> Canchas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<ComplejoServicio> ComplejoServicios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Complejos)
                .WithOne(c => c.Usuario)
                .HasForeignKey(c => c.IdUsuario);


            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Reservas)
                .WithOne(r => r.Usuario)
                .HasForeignKey(r => r.IdUsuario);


            modelBuilder.Entity<Complejo>()
                .HasMany(u => u.Canchas)
                .WithOne(c => c.Complejo)
                .HasForeignKey(c => c.IdComplejo);


            modelBuilder.Entity<Cancha>()
                .HasMany(u => u.Reservas)
                .WithOne(c => c.Cancha)
                .HasForeignKey(c => c.IdCancha);

            modelBuilder.Entity<ComplejoServicio>()
                .HasKey(cs => new {cs.IdComplejo, cs.IdServicio});

            modelBuilder.Entity<ComplejoServicio>()
                .HasOne(cs => cs.Complejo)
                .WithMany(c => c.ComplejoServicios)
                .HasForeignKey(cs => cs.IdComplejo);

            modelBuilder.Entity<ComplejoServicio>()
                .HasOne(cs => cs.Servicio)
                .WithMany(cs => cs.ComplejoServicios)
                .HasForeignKey(cs => cs.IdServicio);

        }

    }
}
