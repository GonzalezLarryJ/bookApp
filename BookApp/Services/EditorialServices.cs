using BookApp.Data;
using BookApp.DTO_s;
using BookApp.IServces;
using BookApp.Mapper;
using BookApp.Models;
using BookApp.Repository;
using BookApp.Servces;

namespace BookApp.Services
{
    public class EditorialServices : IComonServices<EditorialDTO>
    {
       
        private readonly Irepository<BaEditoriales> _repositorio;
        private readonly ICodeGenerator<BaEditoriales> _codigo;

        public List<string> Errors => throw new NotImplementedException();

        public EditorialServices( Irepository<BaEditoriales> repositorio, ICodeGenerator<BaEditoriales> codigo)
        {
           
            _repositorio = repositorio;
            _codigo = codigo;
        }
        public async Task<IEnumerable<EditorialDTO>> Get()
        {
            var solicitud = await _repositorio.Get();
            return solicitud.Select(MapModels.EditorialMapFromDTO);
            
        }

        public async Task<EditorialDTO> GetById(int id)
        {
            var solic = await _repositorio.GetById(id);
            if (solic == null) return null;
            var respuesta = MapModels.EditorialMapFromDTO(solic);
            return respuesta;
        }
        public async Task<EditorialDTO> Add(EditorialDTO dto)
        {
            var code = await _codigo.GenerateAsync("E",e => e.EditorialCode);

            var solicitud = MapModels.EditorialMapToEntity(dto);
            if (solicitud == null ) return null;
            solicitud.EditorialCode = code;
            _repositorio.Add(solicitud);
            await _repositorio.Save();
            var resp = MapModels.EditorialMapFromDTO(solicitud);
            return resp;
        }
        public async Task<EditorialDTO> Update(int id, EditorialDTO dto)
        {
            var solicitud = await _repositorio.GetById(id);
            if (solicitud == null) return null;
            solicitud.Id = dto.Id;
            solicitud.EditorialCode = dto.EditorialCode;
            solicitud.EditorialCity = dto.EditorialCity;
            solicitud.EditorialWeb = dto.EditorialWeb;
            solicitud.EditorialCountry = dto.EditorialCountry;
            solicitud.EditorialName = dto.EditorialName;
            solicitud.BaBook_Id = dto.BaBook_Id;
            solicitud.CreatedDate = dto.CreatedDate;
            solicitud.DeletedDate = dto.DeletedDate;
            solicitud.EditedDate = dto.EditedDate;
            _repositorio.Update(solicitud);
            await _repositorio.Save();
            return MapModels.EditorialMapFromDTO(solicitud);
        }

        public async Task<EditorialDTO> Delete(int id)
        {
            var soli = await _repositorio.GetById(id);
            if (soli == null) return null;
            _repositorio.Delete(soli);
            await _repositorio.Save();
            var resp = MapModels.EditorialMapFromDTO(soli);
            return resp;
        }

        public bool ValidateAdd(EditorialDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(EditorialDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
