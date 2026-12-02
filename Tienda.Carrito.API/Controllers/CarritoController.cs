using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tienda.Carrito.Core.Interfaces;
using Tienda.Carrito.API.DTOs; // Asegúrate de tener tu DTO AgregarCarritoDTO

namespace Tienda.Carrito.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere Token JWT
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoService _service;

        public CarritoController(ICarritoService service) => _service = service;

        /// <summary>
        /// Obtiene el carrito del usuario logueado.
        /// </summary>
        /// <returns>Lista de ítems en el carrito.</returns>
        [HttpGet]
        [ProducesResponseType(200)] // Éxito
        [ProducesResponseType(401)] // Token ausente o inválido
        public async Task<IActionResult> Get()
        {
            int usuarioId = ObtenerUsuarioId();
            var carrito = await _service.ListarCarritoAsync(usuarioId);
            return Ok(carrito);
        }

        /// <summary>
        /// Agrega un producto al carrito (Verifica stock en el Catálogo).
        /// </summary>
        /// <param name="request">Datos del producto a agregar.</param>
        /// <returns>Mensaje de confirmación.</returns>
        [HttpPost]
        [ProducesResponseType(200)] // Éxito
        [ProducesResponseType(400)] // Stock insuficiente o DTO inválido
        [ProducesResponseType(401)] // Token ausente
        public async Task<IActionResult> Post([FromBody] AgregarCarritoDTO request)
        {
            try
            {
                int usuarioId = ObtenerUsuarioId();
                await _service.AgregarAlCarritoAsync(usuarioId, request.ProductoId, request.Cantidad);
                return Ok(new { mensaje = "Producto agregado exitosamente al carrito" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un ítem del carrito (Eliminación lógica).
        /// </summary>
        [HttpDelete("{itemId}")]
        public async Task<IActionResult> Delete(int itemId)
        {
            int usuarioId = ObtenerUsuarioId();
            var exito = await _service.EliminarDelCarritoAsync(usuarioId, itemId);

            if (!exito) return NotFound("Ítem no encontrado en tu carrito.");
            return NoContent();
        }

        // Método auxiliar para leer el ID del usuario desde el Token JWT
        private int ObtenerUsuarioId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) throw new UnauthorizedAccessException("Token no válido");
            return int.Parse(userIdClaim);
        }
    }
}
