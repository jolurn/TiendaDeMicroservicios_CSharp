using System;
using System.Collections.Generic;
using System.Text;

namespace Tienda.Catalogo.Core.Models
{
    /// <summary>
    /// Representa un producto disponible para la venta en el catálogo de la tienda.
    /// </summary>
    public class Producto
    {
        /// <summary>
        /// Identificador único del producto (Llave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre comercial del producto.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario del producto. Se recomienda usar decimal para evitar pérdida de precisión.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Número de unidades disponibles en el inventario.
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// Indica si el producto está activo. Se usa para la eliminación lógica.
        /// </summary>
        public bool Activo { get; set; } = true;

        /// <summary>
        /// Llave Foránea (FK) que relaciona el producto con su categoría (Relación 1:N).
        /// </summary>
        public int CategoriaId { get; set; }

        /// <summary>
        /// Propiedad de navegación hacia la categoría a la que pertenece el producto.
        /// </summary>
        public Categoria Categoria { get; set; } = null!;
    }
}
