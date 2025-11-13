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
    public class FormatoController : ControllerBase
    {
       
        private readonly IComonServices<FormatoDTO> _services;
        public FormatoController( IComonServices<FormatoDTO> services)
        {
           
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<FormatoDTO>> Get()
        {
            var solicitud = await _services.Get();
            if (solicitud == null) return null;
            return solicitud;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FormatoDTO>>GetById(int id)
        {
            var resp = await _services.GetById(id);
            if (resp == null) return NotFound();
            return Ok(resp);
        }

        [HttpPost]
        public async Task<ActionResult<FormatoDTO>>Add(FormatoDTO formatoDTO)
        {
            var sol = await _services.Add(formatoDTO);
            if (sol == null || !ModelState.IsValid) return BadRequest(sol);
            return CreatedAtAction(nameof(GetById), new{ id = sol.Id}, sol);
        }

        [HttpPut]
        public async Task<ActionResult<FormatoDTO>>Update(int id, FormatoDTO dto)
        {
           var respuesta = await _services.Update(id, dto);
            if(respuesta == null || !ModelState.IsValid) return BadRequest(respuesta);
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<FormatoDTO>>Delete(int id)
        {
            var respuesta = await _services.Delete(id);
            if(respuesta == null || !ModelState.IsValid) return BadRequest(respuesta);
            return Ok(respuesta);
        }
    }
}
