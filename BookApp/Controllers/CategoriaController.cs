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
    public class CategoriaController : ControllerBase
    {
        
        private readonly IComonServices<CategoriaDTO> _services;
        public CategoriaController( IComonServices<CategoriaDTO> services)
        {
          
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<CategoriaDTO>> Get() => 
            await _services.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>>GetById(int id)
        {
            var sol = await _services.GetById(id);
            if(sol== null) return NotFound();
            return Ok(sol);
        }

        [HttpPost]public async Task<ActionResult<CategoriaDTO>>Add(CategoriaDTO categoriaDTO)
        {
            var respuesta = await _services.Add(categoriaDTO);
            if(respuesta==null) return NotFound();
            return CreatedAtAction(nameof(GetById), new {id = respuesta.Id }, respuesta);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriaDTO>>Update(int id, CategoriaDTO DTO)
        {
            var resp = await _services.Update(id, DTO);
            if(resp==null) return NotFound();
            return Ok(resp);
        }

        [HttpDelete ("{id}")]
        public async Task<ActionResult<CategoriaDTO>>Delete(int id)
        {
            var sol = await _services.Delete(id);
            if(sol==null) return NotFound();
            return Ok(sol);
        }

    }
}
