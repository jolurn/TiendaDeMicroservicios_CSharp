namespace Tienda.Catalogo.API.DTOs
{
    /// <summary>
    /// Datos que devuelve la API al consultar una categoría.
    /// </summary>
    public class CategoriaReadDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
