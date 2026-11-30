using Microsoft.EntityFrameworkCore;
using Tienda.Carrito.Core.Models;

namespace Tienda.Carrito.Infr.Data
{
    public class CarritoDbContext : DbContext
    {
        public CarritoDbContext(DbContextOptions<CarritoDbContext> options) : base(options) { }

        public DbSet<CarritoItem> CarritoItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Eliminación lógica
            modelBuilder.Entity<CarritoItem>().HasQueryFilter(c => c.Activo);

            // Precisión de decimales
            modelBuilder.Entity<CarritoItem>().Property(c => c.PrecioUnitario).HasPrecision(18, 2);
        }
    }
}
