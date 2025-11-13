using BookApp.Data;
using BookApp.DTO_s;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookApp.Mapper;
using BookApp.Servces;
using Microsoft.AspNetCore.Authorization;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private IComonServices<AutorDTO> _services; 
        public AutorController( IComonServices<AutorDTO> serrvices)
        {
            _services = serrvices;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IEnumerable<AutorDTO>> Get()=>
            await _services.Get();
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<AutorDTO>> GetById(int id)
        {
            var autorDTO = await _services.GetById(id);
            return autorDTO == null ? NotFound(): Ok(autorDTO);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<AutorDTO>> Add(AutorDTO autor)
        {
            //hay que agregar fluent validations
            if (autor == null || !ModelState.IsValid) return BadRequest(autor);

            if (!_services.ValidateAdd(autor)) return BadRequest(_services.Errors);


            var respuesta = await _services.Add(autor);
            return CreatedAtAction(nameof(GetById), new { id = respuesta.ResumenId }, respuesta);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<AutorDTO>> Update(int id, AutorDTO autor)
        {
            if (autor == null) return BadRequest();

            if (!_services.ValidateUpdate(autor)) return BadRequest(_services.Errors);

            var valor = await _services.Update(id,autor);

            if (valor == null) return NotFound($"No se encontró un autor con el Id {id}");
            return Ok(valor);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<AutorDTO>>Delete(int id)
        {
          
            var resultado = await _services.Delete(id);
            return resultado == null ? NotFound() : Ok(resultado);
        }
    }
}
