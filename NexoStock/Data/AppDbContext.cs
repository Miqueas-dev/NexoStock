using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexoStock.Models;

namespace NexoStock.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
      public AppDbContext(DbContextOptions<AppDbContext> opciones)
            :base(opciones)
        {

        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>()
                .HasIndex(categoria => categoria.Nombre)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(cliente => cliente.NumeroDocumento)
                .IsUnique();

            modelBuilder.Entity<Producto>()
                .Property(producto => producto.Precio)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Producto>()
                .HasOne(producto => producto.Categoria)
                .WithMany()
                .HasForeignKey(producto => producto.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
