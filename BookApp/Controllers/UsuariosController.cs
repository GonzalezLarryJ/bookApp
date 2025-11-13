using BookApp.DTO_s;
using BookApp.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using XAct.Messages;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _repository;
        public UsuariosController(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        [Authorize]
        [HttpPost("registtro")]
        public async  Task<IActionResult> Registro([FromBody] UsuarioRegistroDTO usuarioRegistroDTO)
        {
            bool validarNombreUsuarioUnico = _repository.IsUniqueUsuario(usuarioRegistroDTO.NombreUsuario);
            if (!validarNombreUsuarioUnico) return BadRequest("El usuario ya existe");
            var usuario = await _repository.Registro(usuarioRegistroDTO);
            if (usuario == null) BadRequest();
            return Ok(usuario);
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] UsuarioLoginDTO usuarioLoginDTO)
        {
           var respuestaLogin = await _repository.Login(usuarioLoginDTO);
            if (respuestaLogin.Usuario == null || string.IsNullOrEmpty(respuestaLogin.Token))
            {
                return BadRequest("El usuario ya existe");
            }
           
            return Ok(respuestaLogin);
        }


    }
}
