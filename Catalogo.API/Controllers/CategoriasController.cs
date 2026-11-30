using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tienda.Catalogo.API.DTOs;
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repository;

        public CategoriasController(ICategoriaRepository repository) => _repository = repository;

        /// <summary>
        /// Obtiene la lista de todas las categorías activas.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var categorias = await _repository.ObtenerTodosAsync();
            var dtos = categorias.Select(c => new CategoriaReadDTO
            {
                Id = c.Id,
                Nombre = c.Nombre
            });
            return Ok(dtos);
        }

        /// <summary>
        /// Obtiene una categoría por su ID.
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);
            if (categoria == null) return NotFound("Categoría no encontrada o inactiva.");

            var dto = new CategoriaReadDTO { Id = categoria.Id, Nombre = categoria.Nombre };
            return Ok(dto);
        }

        /// <summary>
        /// Crea una nueva categoría. (Solo Administradores)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Post([FromBody] CategoriaCreateDTO request)
        {
            var categoria = new Categoria
            {
                Nombre = request.Nombre,
                Activo = true
            };

            await _repository.AgregarAsync(categoria);
            return Ok(new { mensaje = "Categoría creada con éxito", id = categoria.Id });
        }

        /// <summary>
        /// Actualiza el nombre de una categoría existente. (Solo Administradores)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Put(int id, [FromBody] CategoriaCreateDTO request)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);
            if (categoria == null) return NotFound("Categoría no encontrada o inactiva.");

            categoria.Nombre = request.Nombre;
            await _repository.ActualizarAsync(categoria);

            return NoContent();
        }

        /// <summary>
        /// Elimina lógicamente una categoría. (Solo Administradores)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);
            if (categoria == null) return NotFound("Categoría no encontrada o ya fue eliminada.");

            await _repository.EliminarLogicoAsync(id);
            return NoContent();
        }
    }
}
