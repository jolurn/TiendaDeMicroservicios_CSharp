using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tienda.Catalogo.API.DTOs;
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _repository;

        public ProductosController(IProductoRepository repository) => _repository = repository;

        /// <summary>
        /// Lista todos los productos activos en el catálogo.
        /// </summary>
        [HttpGet]
        [AllowAnonymous] // Cualquiera puede ver el catálogo
        public async Task<IActionResult> Get()
        {
            var productos = await _repository.ObtenerTodosAsync();

            // Mapeo manual a DTO
            var dtos = productos.Select(p => new ProductoReadDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                Categoria = p.Categoria?.Nombre ?? "Sin categoría"
            });

            return Ok(dtos);
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _repository.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound("Producto no encontrado o inactivo.");

            var dto = new ProductoReadDTO
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Categoria = producto.Categoria?.Nombre ?? "Sin categoría"
            };

            return Ok(dto);
        }

        /// <summary>
        /// Crea un nuevo producto en el catálogo. (Solo Administradores)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Post([FromBody] ProductoCreateDTO request)
        {
            var producto = new Producto
            {
                Nombre = request.Nombre,
                Precio = request.Precio,
                Stock = request.Stock,
                CategoriaId = request.CategoriaId,
                Activo = true
            };

            await _repository.AgregarAsync(producto);
            return Ok(new { mensaje = "Producto creado con éxito", id = producto.Id });
        }

        /// <summary>
        /// Actualiza un producto existente. (Solo Administradores)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Put(int id, [FromBody] ProductoCreateDTO request)
        {
            var producto = await _repository.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound("Producto no encontrado o inactivo.");

            producto.Nombre = request.Nombre;
            producto.Precio = request.Precio;
            producto.Stock = request.Stock;
            producto.CategoriaId = request.CategoriaId;

            await _repository.ActualizarAsync(producto);
            return NoContent();
        }

        /// <summary>
        /// Elimina lógicamente un producto (Soft Delete). (Solo Administradores)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _repository.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound("Producto no encontrado o ya fue eliminado.");

            await _repository.EliminarLogicoAsync(id);
            return NoContent();
        }

    }
}
