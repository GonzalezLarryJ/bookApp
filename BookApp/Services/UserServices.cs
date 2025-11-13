using BookApp.Data;
using BookApp.DTO_s;
using BookApp.IServces;
using BookApp.Mapper;
using BookApp.Models;
using BookApp.Repository;
using BookApp.Servces;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Services
{
    public class UserServices : IComonServices<UserDTO>
    {
        private readonly Irepository<BaUser> _repository;

        public List<string> Errors => throw new NotImplementedException();

        public UserServices(Irepository<BaUser> repository)
        {
            _repository = repository;
            
        }

        public async Task<IEnumerable<UserDTO>> Get()
        {
            var solicitud = await _repository.Get();
            return solicitud.Select(MapModels.UserMapFromDTO);

        }

        public async Task<UserDTO> GetById(int id)
        {
            var respuesta = await _repository.GetById(id);
            if (respuesta == null) return null;

            var mostrar = MapModels.UserMapFromDTO(respuesta);
            return mostrar;
        }

        public async Task<UserDTO> Add(UserDTO dto)
        {
            
            var solicitud = MapModels.UserMapToEntity(dto);
            if (solicitud == null) return null;
 
            _repository.Add(solicitud);
            await _repository.Save();
            var respuesta = MapModels.UserMapFromDTO(solicitud);
            return respuesta;

        }

        public async Task<UserDTO> Delete(int id)
        {
            var dato = await _repository.GetById(id);
            if (dato == null) return null;
            
            _repository.Delete(dato);
            await _repository.Save();
            var respuesta = MapModels.UserMapFromDTO(dato);
            return respuesta;
        }

       

        public async Task<UserDTO> Update(int id, UserDTO dto)
        {
            var carga = await _repository.GetById(id);
            if (carga == null) return null;
            carga.BaPerson_Id = dto.BaPerson_Id;
            carga.BaUser_Id = dto.BaUser_Id;
            carga.BaUser_Rol = dto.BaUser_Rol;
            carga.BaUser_Description = dto.BaUser_Description;
            _repository.Update(carga);
            await _repository.Save();
            var respuesta = MapModels.UserMapFromDTO(carga);
            return respuesta;
        }

        public bool ValidateAdd(UserDTO dto)
        {
            return true;
        }

        public bool ValidateUpdate(UserDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
