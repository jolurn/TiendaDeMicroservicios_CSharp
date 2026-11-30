namespace Tienda.Carrito.Core.DTOs
{
    public class ProductoCatalogoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
