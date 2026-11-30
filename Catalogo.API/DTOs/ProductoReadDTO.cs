namespace Tienda.Catalogo.API.DTOs
{
    public class ProductoReadDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; } = string.Empty; // Solo mostramos el nombre de la categoría
    }
}
