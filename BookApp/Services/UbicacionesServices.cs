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
    public class UbicacionesServices : IComonServices<UbicacionesDTO>
    {
        private readonly Irepository<BaUbicaciones> _repository;
        private readonly ICodeGenerator<BaUbicaciones> _codigo;

        public List<string> Errors => throw new NotImplementedException();

        public UbicacionesServices(Irepository<BaUbicaciones> repository, ICodeGenerator<BaUbicaciones> codigo)
        {
            _repository = repository;
            _codigo = codigo;
        }
        public async Task<IEnumerable<UbicacionesDTO>> Get()
        {
            var consulta = await _repository.Get();
            return consulta.Select(MapModels.UbicacionesMapFromDTO);
        }

        public async Task<UbicacionesDTO> GetById(int id)
        {
            var solicitud = await _repository.GetById(id);
            if (solicitud == null) return null;
            var respuesta = MapModels.UbicacionesMapFromDTO(solicitud);
            return respuesta;
        }
        public async Task<UbicacionesDTO> Add(UbicacionesDTO dto)
        {
            var code = await _codigo.GenerateAsync("U",u=>u.ubicacionesCode);

            var solicitud = MapModels.UbicacionesMapToEntity(dto);
            if (solicitud == null) return null;

            solicitud.ubicacionesCode = code;
            _repository.Add(solicitud);
            await _repository.Save();
            var respuesta = MapModels.UbicacionesMapFromDTO(solicitud);
            return respuesta;
        }

        public async Task<UbicacionesDTO> Delete(int id)
        {
            var sol = await _repository.GetById(id);
            if (sol == null) return null;
            _repository.Delete(sol);
            await _repository.Save();
            var resp = MapModels.UbicacionesMapFromDTO(sol);
            return resp;
        }


        public async Task<UbicacionesDTO> Update(int id, UbicacionesDTO dto)
        {
            var solicitud = await _repository.GetById(id);
            if (solicitud == null) return null;
            solicitud.ubicacioneDescripcion = dto.ubicacioneDescripcion;
            solicitud.ubicacionesCode = dto.ubicacionesCode;
            solicitud.UbicacionesRuta = dto.UbicacionesRuta;
            solicitud.EditedDate = dto.EditedDate;
            solicitud.CreatedDate = dto.CreatedDate;
            solicitud.DeletedDate = dto.DeletedDate;
            solicitud.BaBook_Id = dto.BaBook_Id;
            solicitud.Id = dto.Id;
            _repository.Update(solicitud);
            await _repository.Save();

            var resp = MapModels.UbicacionesMapFromDTO(solicitud);
            return resp;
        }

        public bool ValidateAdd(UbicacionesDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(UbicacionesDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
