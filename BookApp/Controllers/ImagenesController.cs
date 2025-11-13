using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Mapper;
using BookApp.Servces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagenesController : ControllerBase
    {
       
        private readonly IComonServices<ImagenesDTO> _services;
        public ImagenesController( IComonServices<ImagenesDTO> services)
        {
           
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<ImagenesDTO>> Get() =>
            await _services.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<ImagenesDTO>> GetById(int id)
        {
            var respuesta = await _services.GetById(id);
            if(respuesta == null || !ModelState.IsValid) return BadRequest(respuesta);
            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<ImagenesDTO>> Add(ImagenesDTO newImagenesDTO)
        {
            var respuesta = await _services.Add(newImagenesDTO);
            if(respuesta == null || !ModelState.IsValid) return BadRequest(respuesta);
            return CreatedAtAction(nameof(GetById), new {id =respuesta.Id}, respuesta);
        }

        [HttpPut]
        public async Task<ActionResult<ImagenesDTO>>Update(int id, ImagenesDTO imagenesDTO)
        {
            var respuesta = await _services.Update(id, imagenesDTO);
            if(respuesta == null || !ModelState.IsValid) return BadRequest(respuesta);
            return Ok(respuesta);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ImagenesDTO>>Delete(int id)
        {
            var respuesta = await _services.Delete(id);
            if (respuesta != null || !ModelState.IsValid) return BadRequest(respuesta);
            return Ok(respuesta);
        }
    }
}
