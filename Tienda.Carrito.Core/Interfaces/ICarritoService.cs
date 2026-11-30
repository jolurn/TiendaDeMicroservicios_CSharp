using System;
using System.Collections.Generic;
using System.Text;
using Tienda.Carrito.Core.Models;

namespace Tienda.Carrito.Core.Interfaces
{
    /// <summary>
    /// Contrato para la lógica de negocio del carrito de compras.
    /// </summary>
    public interface ICarritoService
    {
        /// <summary>
        /// Obtiene los ítems activos del carrito de un usuario.
        /// </summary>
        Task<IEnumerable<CarritoItem>> ListarCarritoAsync(int usuarioId);

        /// <summary>
        /// Agrega un producto al carrito validando su existencia y stock en el Catálogo.
        /// </summary>
        Task AgregarAlCarritoAsync(int usuarioId, int productoId, int cantidad);

        /// <summary>
        /// Elimina lógicamente un ítem del carrito, validando que pertenezca al usuario.
        /// </summary>
        Task<bool> EliminarDelCarritoAsync(int usuarioId, int itemId);
    }
}
