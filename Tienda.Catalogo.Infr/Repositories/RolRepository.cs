using Microsoft.EntityFrameworkCore;
using Tienda.Catalogo.Core.Models;
using Tienda.Catalogo.Infr.Data;
using Tienda.Catalogo.Core.Interfaces;

namespace Tienda.Catalogo.Infr.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly CatalogoDbContext _context;

        public RolRepository(CatalogoDbContext context) => _context = context;

        public async Task<IEnumerable<Rol>> ObtenerTodosAsync()
        {
            return await _context.Roles.AsNoTracking().ToListAsync();
        }

        public async Task<Rol?> ObtenerPorIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<Rol> CrearAsync(Rol rol)
        {
            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();
            return rol;
        }

        public async Task<bool> ActualizarAsync(Rol rol)
        {
            _context.Roles.Update(rol);
            return await _context.SaveChangesAsync() > 0;
        }

        // 👇 NUEVO: Borrado Lógico
        public async Task<bool> EliminarLogicoAsync(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return false;

            rol.Activo = false; // 👈 En lugar de _context.Roles.Remove(rol)
            _context.Roles.Update(rol);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
