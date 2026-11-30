using System;
using System.Collections.Generic;
using System.Text;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.Core.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> ObtenerTodosAsync();
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarLogicoAsync(int id);
    }
}
