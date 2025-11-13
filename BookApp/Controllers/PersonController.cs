using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Models;
using BookApp.Servces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly BookDbContext _db;
        private readonly IComonServices<PersonDTO> _services;
        public PersonController(BookDbContext db, IComonServices<PersonDTO>services)
        {
            _services = services;
            _db = db;
        }

        [HttpGet]
        public async Task<IEnumerable<PersonDTO>> Get() =>

            await _services.Get();


        [HttpGet("{id}")]
        public async Task<ActionResult<PersonDTO>>GetById(int id)
        {
            var respuesta = await _services.GetById(id);
            if (respuesta == null) return BadRequest(respuesta);
            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<PersonDTO>> Add(PersonDTO personDTO)
        {
            var solic = await _services.Add(personDTO);
            if (solic == null) return BadRequest(solic);
            return CreatedAtAction(nameof(GetById), new { id = solic.BaPerson_Id, }, solic);
        }

        [HttpPut ("{id}")]
        public async Task<ActionResult<PersonDTO>> Update(int id, PersonDTO person)
        {
            var respuesta = await _services.Update(id, person);
            if (respuesta == null) return BadRequest(respuesta);
            return Ok(respuesta);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var respuesta = await _services.Delete(id);
            if (respuesta == null) return BadRequest(respuesta);
            return Ok(respuesta);
        } 

    }
}
