using System;
using System.Collections.Generic;
using System.Text;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.Core.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarLogicoAsync(int id);
    }
}
