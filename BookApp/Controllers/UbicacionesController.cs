using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Mapper;
using BookApp.Migrations;
using BookApp.Servces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UbicacionesController : ControllerBase
    {
        private readonly BookDbContext _db;
        private readonly IComonServices<UbicacionesDTO> _services;
        public UbicacionesController(BookDbContext db, IComonServices<UbicacionesDTO> services)
        {
            _db = db;
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<UbicacionesDTO>> Get() =>
            await _services.Get();
       

        [HttpGet("{id}")]
        public async Task<ActionResult<UbicacionesDTO>> GetById(int id)
        {
            var respuesta = await _services.GetById(id);
            if(respuesta == null) return NotFound();
            return CreatedAtAction(nameof(GetById), new { id = respuesta.Id }, respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<UbicacionesDTO>> Add(UbicacionesDTO dto)
        {
            var solicitud = await _services.Add(dto);
            if(solicitud == null) return BadRequest(solicitud);
            return CreatedAtAction(nameof(GetById), new { id = solicitud.Id},  solicitud);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UbicacionesDTO>> Update(int id, UbicacionesDTO ubicacionesDto)
        {
           var resp = await _services.Update(id, ubicacionesDto);
            if (resp == null) return BadRequest(ubicacionesDto);
         
            return Ok(resp);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UbicacionesDTO>>Delete(int id)
        {
            var resp = await _services.Delete(id);
            return Ok($"Se elimino la ubicación del registro: {resp.BaBook_Id}");
        }
    }
}
