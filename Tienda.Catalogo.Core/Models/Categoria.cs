using System;
using System.Collections.Generic;
using System.Text;

namespace Tienda.Catalogo.Core.Models
{
    /// <summary>
    /// Representa una categoría que agrupa productos del catálogo.
    /// </summary>
    public class Categoria
    {
        /// <summary>
        /// Identificador único de la categoría (Llave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre descriptivo de la categoría.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Indica si la categoría está activa. Se usa para la eliminación lógica.
        /// </summary>
        public bool Activo { get; set; } = true;

        /// <summary>
        /// Colección de productos asociados a esta categoría.
        /// </summary>
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
