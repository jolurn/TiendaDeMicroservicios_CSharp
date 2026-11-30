using Tienda.Carrito.Core.DTOs;

namespace Tienda.Carrito.Core.Interfaces
{
    public interface ICatalogoService
    {
        // Retorna los datos del producto si existe, o null si no.
        Task<ProductoCatalogoDTO?> ObtenerProductoAsync(int productoId);
    }
}
