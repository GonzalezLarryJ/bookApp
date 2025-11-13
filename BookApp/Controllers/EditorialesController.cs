using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Mapper;
using BookApp.Models;
using BookApp.Servces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EditorialesController : ControllerBase
    {
        private readonly BookDbContext _db;
        private readonly IComonServices<EditorialDTO> _services;
        public EditorialesController(IComonServices<EditorialDTO> services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<EditorialDTO>> Get() =>
            await _services.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<EditorialDTO>> GetById(int id)
        {
            var solicitud = await _services.GetById(id);
            if(solicitud == null) return NotFound();
            return Ok(solicitud);
        }

        [HttpPost]
        public async Task<ActionResult<EditorialDTO>> Add(EditorialDTO editorialDTO)
        {

            var resp = await _services.Add(editorialDTO);
            if(resp == null) return BadRequest();
            return CreatedAtAction(nameof(GetById), new { id = resp.Id }, resp);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EditorialDTO>> Update(int id, EditorialDTO dto)
        {
           var solic = await _services.Update(id, dto);
            if(solic == null || !ModelState.IsValid) return NotFound();
            return Ok(solic);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<EditorialDTO>> Delete(int id)
        {
           var solic = await _services.Delete(id);
            if(solic != null) return Ok(solic);
            return BadRequest();
        }
    }
}
