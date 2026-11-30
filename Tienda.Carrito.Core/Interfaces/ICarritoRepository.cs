using System;
using System.Collections.Generic;
using System.Text;
using Tienda.Carrito.Core.Models;

namespace Tienda.Carrito.Core.Interfaces
{
    /// <summary>
    /// Contrato para el acceso a datos de los ítems del carrito de compras.
    /// </summary>
    public interface ICarritoRepository
    {
        /// <summary>
        /// Obtiene todos los ítems activos del carrito pertenecientes a un usuario específico.
        /// </summary>
        /// <param name="usuarioId">ID del usuario dueño del carrito.</param>
        Task<IEnumerable<CarritoItem>> ObtenerPorUsuarioAsync(int usuarioId);

        /// <summary>
        /// Obtiene un ítem del carrito por su ID.
        /// </summary>
        Task<CarritoItem?> ObtenerPorIdAsync(int id);

        /// <summary>
        /// Agrega un nuevo ítem al carrito en la base de datos.
        /// </summary>
        Task AgregarAsync(CarritoItem item);

        /// <summary>
        /// Aplica una eliminación lógica a un ítem del carrito (lo marca como inactivo).
        /// </summary>
        Task EliminarLogicoAsync(int id);
    }
}
