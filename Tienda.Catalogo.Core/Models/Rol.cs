using System;
using System.Collections.Generic;
using System.Text;

namespace Tienda.Catalogo.Core.Models
{
    // <summary>
    /// Representa un rol o nivel de acceso dentro del sistema (Ej. Administrador, Cliente).
    /// </summary>
    public class Rol
    {
        /// <summary>
        /// Identificador único del rol (Llave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del rol.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Indica si el rol está activo en el sistema.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}
