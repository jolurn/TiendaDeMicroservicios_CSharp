using Microsoft.EntityFrameworkCore;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.Infr.Data
{
    /// <summary>
    /// Contexto de base de datos para el microservicio de Catálogo.
    /// </summary>
    public class CatalogoDbContext : DbContext
    {
        public CatalogoDbContext(DbContextOptions<CatalogoDbContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Filtros globales para Eliminación Lógica
            modelBuilder.Entity<Categoria>().HasQueryFilter(c => c.Activo);
            modelBuilder.Entity<Rol>().HasQueryFilter(r => r.Activo);
            modelBuilder.Entity<Usuario>().HasQueryFilter(u => u.Activo);
            modelBuilder.Entity<Producto>().HasQueryFilter(p => p.Activo); // 👈 Filtro para productos

            // SEED DATA (Datos iniciales) - Sesión 5
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Cliente" },
                new Rol { Id = 2, Nombre = "Administrador" }
            );

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Tecnología" },
                new Categoria { Id = 2, Nombre = "Alimentos" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Television", Precio = 1000.99m, Stock = 100, CategoriaId = 1 },
                new Producto { Id = 2, Nombre = "Mantequilla", Precio = 4.99m, Stock = 50, CategoriaId = 2 },
                new Producto { Id = 3, Nombre = "Cuaderno", Precio = 15.49m, Stock = 75, CategoriaId = 1 },
                new Producto { Id = 4, Nombre = "Pollo Roaster", Precio = 49.49m, Stock = 13, CategoriaId = 2 }
            );

            // FLUENT API: Precisión de decimales
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            // Relaciones
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict); // Evita borrar una categoría con productos

            // Índices únicos
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Rol>().HasIndex(r => r.Nombre).IsUnique();
        }
    }
}
