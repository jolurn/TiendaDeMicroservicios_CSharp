using System.ComponentModel.DataAnnotations;

namespace Tienda.Catalogo.API.DTOs
{
    /// <summary>
    /// Datos requeridos para crear o actualizar un producto.
    /// </summary>
    public class ProductoCreateDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
    }
}
