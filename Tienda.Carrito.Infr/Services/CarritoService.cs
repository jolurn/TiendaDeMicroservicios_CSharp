using Tienda.Carrito.Core.Interfaces;
using Tienda.Carrito.Core.Models;

namespace Tienda.Carrito.Infr.Services
{
    /// <summary>
    /// Implementación de la lógica de negocio del carrito.
    /// </summary>
    public class CarritoService : ICarritoService
    {
        private readonly ICarritoRepository _repository;
        private readonly ICatalogoService _catalogoService;

        public CarritoService(ICarritoRepository repository, ICatalogoService catalogoService)
        {
            _repository = repository;
            _catalogoService = catalogoService;
        }

        public async Task<IEnumerable<CarritoItem>> ListarCarritoAsync(int usuarioId)
        {
            return await _repository.ObtenerPorUsuarioAsync(usuarioId);
        }

        public async Task AgregarAlCarritoAsync(int usuarioId, int productoId, int cantidad)
        {
            // 1. Llamada HTTP al microservicio de Catálogo (¡La magia de los microservicios!)
            var producto = await _catalogoService.ObtenerProductoAsync(productoId);

            if (producto == null)
                throw new Exception("El producto no existe en el catálogo.");

            if (producto.Stock < cantidad)
                throw new Exception($"Stock insuficiente. Solo quedan {producto.Stock} unidades disponibles.");

            // 2. Si todo está bien, creamos el ítem guardando una "copia" de los datos del producto
            var item = new CarritoItem
            {
                UsuarioId = usuarioId,
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre, // Guardamos el nombre en caché
                PrecioUnitario = producto.Precio, // Guardamos el precio al momento de la compra
                Cantidad = cantidad,
                Activo = true
            };

            // 3. Guardamos en la base de datos del Carrito
            await _repository.AgregarAsync(item);
        }

        public async Task<bool> EliminarDelCarritoAsync(int usuarioId, int itemId)
        {
            // 1. Buscamos el ítem por su ID
            var item = await _repository.ObtenerPorIdAsync(itemId);

            // 2. Validamos que exista
            if (item == null) return false;

            // 3. REGLA DE NEGOCIO: Validar que el ítem le pertenezca al usuario logueado
            // Si un usuario intenta borrar el carrito de otro, lo bloqueamos por seguridad.
            if (item.UsuarioId != usuarioId)
                throw new UnauthorizedAccessException("No tienes permiso para eliminar este ítem del carrito.");

            // 4. Eliminación lógica
            await _repository.EliminarLogicoAsync(itemId);
            return true;
        }
    }
}
