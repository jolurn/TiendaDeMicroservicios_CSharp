using System.ComponentModel.DataAnnotations;

namespace Tienda.Carrito.API.DTOs
{
    /// <summary>
    /// Datos requeridos para agregar un producto al carrito de compras.
    /// </summary>
    public class AgregarCarritoDTO
    {
        /// <summary>
        /// Identificador del producto que se desea agregar (vive en el microservicio de Catálogo).
        /// </summary>
        [Required(ErrorMessage = "El ID del producto es obligatorio.")]
        public int ProductoId { get; set; }

        /// <summary>
        /// Cantidad de unidades que se desean agregar.
        /// </summary>
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }
    }
}
