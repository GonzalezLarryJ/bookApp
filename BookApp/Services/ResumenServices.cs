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
    public class ResumenServices : IComonServices<ResumenDTO>
    {
        private readonly Irepository<BaResumen> _irepository;
        private readonly ICodeGenerator<BaResumen> _codigo;

        public List<string> Errors => throw new NotImplementedException();

        public ResumenServices(ICodeGenerator<BaResumen> codigo,Irepository<BaResumen> irepository)
        {
            _irepository = irepository;
            _codigo = codigo;
        }
        public async Task<IEnumerable<ResumenDTO>> Get()
        {
            var respuesta = await _irepository.Get();
            return respuesta.Select(MapModels.ResumenMapFromDto);
        }

        public async Task<ResumenDTO> GetById(int id)
        {
            var respuesta = await _irepository.GetById(id);
            if (respuesta == null) return null;
            var devuelve = MapModels.ResumenMapFromDto(respuesta);
            return devuelve;
        }
        public async Task<ResumenDTO> Add(ResumenDTO dto)
        {
            var code = await _codigo.GenerateAsync("R", r => r.ResumeCode);
            var respuesta = MapModels.ResumenMapToEntity(dto);
            if (respuesta == null) return null;
            respuesta.ResumeCode = code;
            _irepository.Add(respuesta);
            await _irepository.Save();
            var retorno = MapModels.ResumenMapFromDto(respuesta);
            return retorno;
        }

        public async Task<ResumenDTO> Delete(int id)
        {
            var solicitud = await _irepository.GetById(id);
            if (solicitud == null) return null;
            _irepository.Delete(solicitud);
            await _irepository.Save();

            var respuesta = MapModels.ResumenMapFromDto(solicitud);
            return respuesta;
        }

       

        public async Task<ResumenDTO> Update(int id, ResumenDTO dto)
        {
            var resp = await _irepository.GetById(id);
            if (resp == null) return null;
            resp.ResumenId = dto.ResumenId;
            resp.CreatedDate = dto.CreatedDate;
            resp.ResumeCode = dto.ResumeCode;
            resp.ResumenName = dto.ResumenName;
            resp.ResumenContents = dto.ResumenContents;
            resp.DeletedDate = dto.DeletedDate;
            resp.BookId = dto.BookId;
            resp.EditedDate = dto.EditedDate;
            _irepository.Add(resp);
            await _irepository.Save();

            var mostrar = MapModels.ResumenMapFromDto(resp);
            return mostrar;
        }

        public bool ValidateAdd(ResumenDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(ResumenDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
