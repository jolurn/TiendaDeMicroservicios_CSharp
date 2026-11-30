using System;
using System.Collections.Generic;
using System.Text;

namespace Tienda.Catalogo.Core.Models
{
    /// <summary>
    /// Representa a un usuario registrado en la aplicación (Administrador o Cliente).
    /// </summary>
    public class Usuario
    {
        /// <summary>
        /// Identificador único del usuario (Llave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico utilizado para identificar al usuario (debe ser único).
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña del usuario (almacenada en formato Hash usando BCrypt).
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Indica si el usuario está activo. Se usa para la eliminación lógica.
        /// </summary>
        public bool Activo { get; set; } = true;

        /// <summary>
        /// Llave Foránea (FK) que relaciona al usuario con su rol.
        /// </summary>
        public int RolId { get; set; }

        /// <summary>
        /// Propiedad de navegación hacia el rol del usuario.
        /// </summary>
        public Rol Rol { get; set; } = null!;
    }
}
