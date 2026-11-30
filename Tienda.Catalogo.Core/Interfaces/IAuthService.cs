using System;
using System.Collections.Generic;
using System.Text;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.Core.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegistrarUsuarioAsync(string email, string password, int rolId);
        Task<string?> LoginAsync(string email, string password);
    }
}
