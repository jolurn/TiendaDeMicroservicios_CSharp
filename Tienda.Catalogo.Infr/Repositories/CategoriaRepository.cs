using Microsoft.EntityFrameworkCore;
using Tienda.Catalogo.Core.Models;
using Tienda.Catalogo.Infr.Data;
using Tienda.Catalogo.Core.Interfaces;

namespace Tienda.Catalogo.Infr.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly CatalogoDbContext _context;

        public CategoriaRepository(CatalogoDbContext context) => _context = context;

        public async Task<IEnumerable<Categoria>> ObtenerTodosAsync()
        {
            // El HasQueryFilter del DbContext ya oculta las inactivas
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AgregarAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarLogicoAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                categoria.Activo = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}
