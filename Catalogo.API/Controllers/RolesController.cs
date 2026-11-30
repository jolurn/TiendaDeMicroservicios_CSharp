using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tienda.Catalogo.API.DTOs;
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Core.Models;

namespace Tienda.Catalogo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class RolesController : ControllerBase
    {
        private readonly IRolRepository _repository;
        public RolesController(IRolRepository repository) => _repository = repository;

        /// <summary>
        /// Obtiene la lista de todos los roles activos.
        /// </summary>
        /// <returns>Lista de roles disponibles.</returns>
        /// <response code="200">Retorna la lista de roles exitosamente.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RolReadDTO>), 200)]
        public async Task<IActionResult> Get()
        {
            var roles = await _repository.ObtenerTodosAsync();
            var dtos = roles.Select(r => new RolReadDTO { Id = r.Id, Nombre = r.Nombre });
            return Ok(dtos);
        }

        /// <summary>
        /// Crea un nuevo rol en el sistema.
        /// </summary>
        /// <param name="dto">Datos del nuevo rol.</param>
        /// <response code="200">Rol creado exitosamente.</response>
        /// <response code="400">Datos inválidos.</response>
        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Post([FromBody] RolCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var rol = new Rol { Nombre = dto.Nombre };
            await _repository.CrearAsync(rol);
            return Ok(new { Mensaje = "Rol creado exitosamente", Id = rol.Id });
        }

        /// <summary>
        /// Actualiza el nombre de un rol existente.
        /// </summary>
        /// <param name="id">ID del rol a actualizar.</param>
        /// <param name="dto">Nuevos datos del rol.</param>
        /// <response code="204">Rol actualizado correctamente.</response>
        /// <response code="404">Rol no encontrado.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Put(int id, [FromBody] RolCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var rolExistente = await _repository.ObtenerPorIdAsync(id);
            if (rolExistente == null) return NotFound(new { mensaje = "Rol no encontrado" });

            rolExistente.Nombre = dto.Nombre;
            await _repository.ActualizarAsync(rolExistente);
            return NoContent();
        }

        /// <summary>
        /// Desactiva un rol del sistema (Borrado Lógico).
        /// </summary>
        /// <param name="id">ID del rol a desactivar.</param>
        /// <response code="200">Rol desactivado correctamente.</response>
        /// <response code="404">Rol no encontrado.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _repository.EliminarLogicoAsync(id);
            if (!eliminado) return NotFound(new { mensaje = "Rol no encontrado" });

            return Ok(new { Mensaje = "Rol desactivado (Soft Delete) correctamente." });
        }
    }
}
