using System.IdentityModel.Tokens.Jwt; // Para JwtSecurityTokenHandler
using System.Security.Claims;          // Para ClaimTypes
using System.Text;                     // Para Encoding
using Microsoft.Extensions.Configuration; // Para IConfiguration
using Microsoft.IdentityModel.Tokens;  // Para SymmetricSecurityKey, SigningCredentials, etc.
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Core.Models;
using Tienda.Catalogo.Infr.Data;
using Microsoft.EntityFrameworkCore;

namespace Tienda.Catalogo.Infr.Services
{
    public class AuthService : IAuthService
    {
        private readonly CatalogoDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(CatalogoDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<bool> RegistrarUsuarioAsync(string email, string password, int rolId)
        {
            // 1. Validamos que el correo no exista.
            if (await _context.Usuarios.AnyAsync(u => u.Email == email)) return false;

            // 2. 👇 ENCRIPTACIÓN CON BCRYPT (Sesión 1)
            // HashPassword transforma "1234" en un texto ininteligible ($2a$11$...).
            string pwd = BCrypt.Net.BCrypt.HashPassword(password);

            var nuevoUsuario = new Usuario { Email = email, Password = pwd, RolId = rolId };
            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            // 1. Buscamos al usuario e incluimos su Rol (Eager Loading - Sesión 9).
            var usuario = await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Email == email);

            // 2. 👇 VERIFICACIÓN CON BCRYPT (Sesión 1)
            // Verify compara la contraseña plana con el Hash de la BD.
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.Password)) return null;

            // 3. 👇 CREACIÓN DE LOS CLAIMS (Sesión 1)
            // Los Claims son los datos que viajarán dentro del Token (quién es y qué rol tiene).
            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
            };

            // 4. Firmamos el Token con la llave secreta del appsettings.json.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
