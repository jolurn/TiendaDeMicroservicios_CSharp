using System.ComponentModel.DataAnnotations;

namespace Tienda.Catalogo.API.DTOs
{
    /// <summary>
    /// Datos requeridos para crear o actualizar una categoría.
    /// </summary>
    public class CategoriaCreateDTO
    {
        /// <summary>
        /// Nombre descriptivo de la categoría.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;
    }
}
