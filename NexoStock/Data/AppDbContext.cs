using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexoStock.Models;

namespace NexoStock.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> opciones)
            : base(opciones)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Producto> Productos { get; set; }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Venta> Ventas { get; set; }

        public DbSet<DetalleVenta> DetallesVenta { get; set; }

        public DbSet<MensajeChat> MensajesChat { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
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

            // Venta -> Cliente
            modelBuilder.Entity<Venta>()
                .HasOne(venta => venta.Cliente)
                .WithMany()
                .HasForeignKey(venta => venta.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Venta -> Usuario
            modelBuilder.Entity<Venta>()
                .HasOne(venta => venta.Usuario)
                .WithMany()
                .HasForeignKey(venta => venta.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // Venta -> Detalle
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(detalle => detalle.Venta)
                .WithMany(venta => venta.Detalles)
                .HasForeignKey(detalle => detalle.IdVenta)
                .OnDelete(DeleteBehavior.Cascade);

            // Detalle -> Producto
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(detalle => detalle.Producto)
                .WithMany()
                .HasForeignKey(detalle => detalle.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .Property(venta => venta.Total)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(detalle => detalle.PrecioUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(detalle => detalle.Subtotal)
                .HasPrecision(10, 2);

            // Índice para acelerar consultas del chat
            modelBuilder.Entity<MensajeChat>()
                .HasIndex(mensaje => mensaje.FechaEnvio);

            modelBuilder.Entity<MensajeChat>()
                .HasIndex(mensaje => mensaje.Remitente);

            modelBuilder.Entity<MensajeChat>()
                .HasIndex(mensaje => mensaje.Destinatario);
        }
    }
}