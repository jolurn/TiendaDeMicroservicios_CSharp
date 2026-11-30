using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Core.Models;
using Tienda.Catalogo.Infr.Data;

namespace Tienda.Catalogo.Infr.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly CatalogoDbContext _context;

        public ProductoRepository(CatalogoDbContext context) => _context = context;

        public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
        {
            // Usamos Include para traer la Categoría (JOIN)
            return await _context.Productos.Include(p => p.Categoria).ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AgregarAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarLogicoAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                producto.Activo = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}
