
namespace Tienda.Carrito.Core.Models
{
    /// <summary>
    /// Representa un producto seleccionado por el usuario para comprar.
    /// </summary>
    public class CarritoItem
    {
        public int Id { get; set; }

        /// <summary>
        /// ID del producto (Vive en el microservicio de Catálogo).
        /// </summary>
        public int ProductoId { get; set; }

        /// <summary>
        /// Nombre del producto (Guardado en caché al momento de agregarlo).
        /// </summary>
        public string NombreProducto { get; set; } = string.Empty;

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// ID del usuario que agregó el item (Sacado del Token JWT).
        /// </summary>
        public int UsuarioId { get; set; }

        public bool Activo { get; set; } = true;
    }
}
