using Tienda.Carrito.Core.Interfaces;
using Tienda.Carrito.Core.Models;
using Tienda.Carrito.Infr.Data;
using Microsoft.EntityFrameworkCore;

namespace Tienda.Carrito.Infr.Repositories
{
    /// <summary>
    /// Implementación del repositorio de carrito usando Entity Framework Core.
    /// </summary>
    public class CarritoRepository : ICarritoRepository
    {
        private readonly CarritoDbContext _context;

        public CarritoRepository(CarritoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CarritoItem>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            // Gracias al HasQueryFilter configurado en el DbContext, 
            // esto solo traerá automáticamente los ítems con Activo == true.
            return await _context.CarritoItems
                .Where(c => c.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<CarritoItem?> ObtenerPorIdAsync(int id)
        {
            return await _context.CarritoItems.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AgregarAsync(CarritoItem item)
        {
            await _context.CarritoItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarLogicoAsync(int id)
        {
            // Buscamos el ítem. EF Core ignorará los que ya están inactivos gracias al filtro.
            var item = await _context.CarritoItems.FindAsync(id);

            if (item != null)
            {
                item.Activo = false; // Eliminación lógica
                await _context.SaveChangesAsync();
            }
        }
    }
}
