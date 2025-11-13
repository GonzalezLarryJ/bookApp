using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Models;
using BookApp.Servces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly BookDbContext _db;
        private readonly IComonServices<UserDTO> _services;
        public UserController(BookDbContext db, IComonServices<UserDTO> services)
        {
            _db = db;
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<UserDTO>> Get() =>
            await _services.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>>GetById(int id)
        {
            var mostrar = await _services.GetById(id);
            if(mostrar == null)return NotFound();
            return Ok(mostrar);
        }

        [HttpPost]
        public async Task<ActionResult<UserDTO>>Add(UserDTO userDTO)
        {
            var dato = await _services.Add(userDTO);
            if (dato == null)return BadRequest(userDTO);
            
            return CreatedAtAction(nameof(GetById), new { id = dato.BaUser_Id }, dato);
        }

        [HttpPut]
        public async Task<ActionResult<UserDTO>> Update(int id, UserDTO userDTO)
        {
            
            var respuesta = await _services.Update(id, userDTO);
            if (respuesta == null) return BadRequest(userDTO);
            return Ok(userDTO);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UserDTO>>delete(int id)
        {
            var dato = await _services.Delete(id);
            if (dato == null) return NotFound(); 
            return Ok(dato);
        }
    }
}
