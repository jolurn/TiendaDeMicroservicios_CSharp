using Microsoft.AspNetCore.Mvc;
using Tienda.Catalogo.API.DTOs;
using Tienda.Catalogo.Core.Interfaces;

namespace Tienda.Catalogo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // [D] DIP: Inyectamos la abstracción, no la clase AuthService real.
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDTO registroDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // [S] SRP: El controlador NO encripta contraseñas, eso es tarea del servicio.
            var exito = await _authService.RegistrarUsuarioAsync(registroDTO.Email, registroDTO.Password, registroDTO.RolId);

            if (!exito) return BadRequest("El correo electrónico ya está en uso.");
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // El servicio se encarga de validar BCrypt y generar el JWT.
            var token = await _authService.LoginAsync(loginDTO.Email, loginDTO.Password);

            if (token == null) return Unauthorized("Credenciales inválidas.");
            return Ok(new { Token = token });
        }
    }
}
