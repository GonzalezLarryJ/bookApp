using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Models;
using BookApp.Servces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        
        private IComonServices<BookDTO> _services;
        private readonly IValidator<BookDTO> _validator;
        public BooksController( IComonServices<BookDTO> services, IValidator<BookDTO> validator)
        {
           _validator = validator; 
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<BookDTO>> Get()=>
            await _services.Get();
       

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDTO>> GetById(int id)
        {
           var solicitud = await _services.GetById(id);
           if(solicitud == null) return NotFound();
           return Ok(solicitud);
        }

        [HttpPost]
        public async Task<ActionResult<BookDTO>> Add(BookDTO book)
        {
            var validationResult = await _validator.ValidateAsync(book);
            if (!validationResult.IsValid) return BadRequest(validationResult.Errors);

            if (!_services.ValidateAdd(book)) return BadRequest(_services.Errors);

            var respuesta = await _services.Add(book);
            if (respuesta == null) return NotFound();
            return CreatedAtAction(nameof(GetById), new { id = respuesta.BaBook_Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BookDTO>>Uodate(int id, BookDTO book)
        {
           var consulta = await _services.Update(id, book);
            if (consulta == null) return NotFound();
            return Ok(consulta);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<BookDTO>>Delete(int id)
        {
           var respuesta = await _services.Delete(id);
            if(respuesta == null) return NotFound();
            return Ok(respuesta);
        }
    }
}
