using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Mapper;
using BookApp.Servces;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Services
{
    public class PersonServices : IComonServices<PersonDTO>
    {
        private readonly BookDbContext _db;

        public List<string> Errors => throw new NotImplementedException();

        public PersonServices(BookDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<PersonDTO>> Get()
        {
            var solicitud = await _db.Persons.ToListAsync();
           return solicitud.Select(MapModels.PersonMapFromDTO);
            
        }

        public async Task<PersonDTO> GetById(int id)
        {
            var solic = await _db.Persons.FindAsync(id);
            if (solic == null) return null;
            var resp = MapModels.PersonMapFromDTO(solic);
            return resp;
        }

        public async Task<PersonDTO> Add(PersonDTO dto)
        {
            var solic = MapModels.PersonMapToEntity(dto);
            await _db.Persons.AddAsync(solic);
            await _db.SaveChangesAsync();
            var resp = MapModels.PersonMapFromDTO(solic);
            return resp;
        }

        public async Task<PersonDTO> Delete(int id)
        {
            var solic =  await _db.Persons.FindAsync(id);
            if (solic == null) return null;
            _db.Persons.Remove(solic);
            await _db.SaveChangesAsync();
            var resp = MapModels.PersonMapFromDTO(solic);
            return resp;
        }


        public async Task<PersonDTO> Update(int id, PersonDTO dto)
        {
            var solicitud = await _db.Persons.FindAsync(id);
            if (solicitud == null) return null;
            solicitud.BaPerson_Id = dto.BaPerson_Id;
            solicitud.BaPerson_code = dto.BaPerson_code;
            solicitud.BaPerson_direction = dto.BaPerson_direction;
            solicitud.BaPerson_name = dto.BaPerson_name;
            solicitud.BaPerson_profesion = dto.BaPerson_profesion;
            await _db.SaveChangesAsync();
            var respuesta = MapModels.PersonMapFromDTO(solicitud);
            return respuesta;
        }

        public bool ValidateAdd(PersonDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(PersonDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
