using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using XSystem.Security.Cryptography;

namespace BookApp.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BookDbContext _dbContext;
        private string _claveSecreta;
        public UsuarioRepository(BookDbContext dbContext, IConfiguration configuration)
        {
           _dbContext = dbContext;
           _claveSecreta = configuration.GetValue<string>("ApiSetting:Secreta");
        }
        public Usuario GetUsuario(int usuarioId)
        {
            return _dbContext.Usuarios.FirstOrDefault(u => u.id == usuarioId);
        }

        public ICollection<Usuario> GetUsuarios()
        {
            return _dbContext.Usuarios.OrderBy(u => u.id).ToList();
        }

        public bool IsUniqueUsuario(string usuario)
        {
            var usuarioDb = _dbContext.Usuarios.FirstOrDefault(u => u.NombreUsuario == usuario);
            if (usuarioDb == null)
            {
                return true;
            }
            return false;

        }

        public async Task<UsuarioLoginREspuestaDTO> Login(UsuarioLoginDTO usuarioLoginDTO)
        {
            var usuario = _dbContext.Usuarios.FirstOrDefault(
                u => u.NombreUsuario.ToLower() == usuarioLoginDTO.NombreUsuario.ToLower()
            );

            if (usuario == null)
            {
                return new UsuarioLoginREspuestaDTO()
                {
                    Token = "",
                    Usuario = null
                };
            }

            var hasher = new PasswordHasher<Usuario>();
            var resultado = hasher.VerifyHashedPassword(usuario, usuario.Password, usuarioLoginDTO.Password);
            // segundo parámetro = hash guardado en la BD

            if (resultado == PasswordVerificationResult.Failed)
            {
                return new UsuarioLoginREspuestaDTO()
                {
                    Token = "",
                    Usuario = null
                };
            }

            // Generar token JWT
            var manejadorToken = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_claveSecreta);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.Name, usuario.NombreUsuario.ToString())
        }),
                Expires = DateTime.UtcNow.AddDays(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = manejadorToken.CreateToken(tokenDescriptor);

            // 🔹 Mapeamos el usuario a DTO
            var usuarioDTO = new UsuarioDTO
            {
                Id = usuario.id,
                NombreUsuario = usuario.NombreUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email
            };

            // 🔹 Retornamos respuesta
            var usuarioLoginRespuestaDTO = new UsuarioLoginREspuestaDTO
            {
                Token = manejadorToken.WriteToken(token),
                Usuario = usuarioDTO
            };

            return usuarioLoginRespuestaDTO;
        }

      
        public async Task<Usuario> Registro(UsuarioRegistroDTO usuarioRegistroDTO)
        {
            // Verificamos si el usuario ya existe
            if (_dbContext.Usuarios.Any(u =>
                u.NombreUsuario.ToLower() == usuarioRegistroDTO.NombreUsuario.ToLower()))
            {
                throw new Exception("El nombre de usuario ya está en uso.");
            }

            // Creamos la instancia del usuario
            var usuario = new Usuario
            {
                NombreUsuario = usuarioRegistroDTO.NombreUsuario,
                Nombre = usuarioRegistroDTO.Nombre,
                Email = usuarioRegistroDTO.Email,
                Password = usuarioRegistroDTO.Password,
            };

            // Hasheamos la contraseña
            var hasher = new PasswordHasher<Usuario>();
            usuario.Password = hasher.HashPassword(usuario, usuarioRegistroDTO.Password);

            // Guardamos el usuario en la base de datos
            _dbContext.Usuarios.Add(usuario);
            await _dbContext.SaveChangesAsync();

            return usuario;
        }
    }
}
