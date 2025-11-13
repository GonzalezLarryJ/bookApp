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
    public class ResumenController : ControllerBase
    {
        private readonly BookDbContext _db;
        private readonly IComonServices<ResumenDTO> _services;
        public ResumenController(BookDbContext db, IComonServices<ResumenDTO> services)
        {
            _services = services;
            _db = db;
        }

        [HttpGet]
        public async Task<IEnumerable<ResumenDTO>> Get() =>
            await _services.Get(); 

        [HttpGet("{id}")]
        public async Task<ActionResult<ResumenDTO>> GetById(int id)
        {
            var solicitud = await _services.GetById(id);
            if(solicitud == null) return NotFound();
            return Ok(solicitud);
        }

        [HttpPost]
        public async Task<ActionResult<ResumenDTO>> Add(ResumenDTO resumen)
        {
           var solicitud = await _services.Add(resumen);
            if(solicitud == null) return BadRequest(resumen);
            return CreatedAtAction(nameof(GetById), new { id= solicitud.ResumenId}, solicitud);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResumenDTO>> Update(int id, ResumenDTO dto)
        {
            var solicitud = await _services.Update(id, dto);
            if(solicitud == null) return BadRequest(dto);
            return Ok(solicitud);
        }

        [HttpDelete]
        public async Task<ActionResult<ResumenDTO>>Delete(int id)
        {
           var solicitud = await _services.Delete(id);
            if(solicitud == null) return NotFound($"No se encontró el registro: {id}");
            return Ok(solicitud.ResumenName);
        }

        
    }
}
