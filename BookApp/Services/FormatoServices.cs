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
    public class FormatoServices : IComonServices<FormatoDTO>
    {
        
        private readonly Irepository<BaFormato> _repository;
        private readonly ICodeGenerator<BaFormato> _codigo;
        public FormatoServices( Irepository<BaFormato> repository, ICodeGenerator<BaFormato> codigo)
        {
            _repository = repository;
            _codigo = codigo;
        }

        public List<string> Errors => throw new NotImplementedException();

        public async Task<FormatoDTO> Add(FormatoDTO dto)
        {
            var code = await _codigo.GenerateAsync("F", f => f.FormatoCode);
            if (dto == null) return null;
            var sol = MapModels.FormatoMapToEntity(dto);
            sol.FormatoCode = code;
            _repository.Add(sol);
            await _repository.Save();
            var resp = MapModels.FormatoMapFromDTO(sol);
            return resp;
        }

        public async  Task<FormatoDTO> Delete(int id)
        {
            var solic = await _repository.GetById(id);
            if (solic == null) return null;
            _repository.Delete(solic);
            await _repository.Save();
            var respuesta = MapModels.FormatoMapFromDTO(solic);
            return respuesta;
        }

        public async Task<IEnumerable<FormatoDTO>> Get()
        {
            var solic = await _repository.Get();
            return solic.Select(MapModels.FormatoMapFromDTO);
        }

        public async Task<FormatoDTO> GetById(int id)
        {
            var solic = await _repository.GetById(id);
            if (solic == null) return null;
            var resp = MapModels.FormatoMapFromDTO(solic);
            return resp;
        }

        public async Task<FormatoDTO> Update(int id, FormatoDTO dto)
        {
            var sol = await _repository.GetById(id);
            if (sol == null) return null;
            sol.FormatoDescripcion = dto.FormatoDescripcion;
            sol.FormatoExtension = dto.FormatoExtension;
            sol.FormatoCode = dto.FormatoCode;
            sol.FormatoName = dto.FormatoName;
            sol.BaBook_Id = dto.BaBook_Id;
            sol.CreatedDate = dto.CreatedDate;
            sol.EditedDate = DateTime.Now;
            sol.DeletedDate = dto.DeletedDate;
            sol.Id = sol.Id;
            _repository.Update(sol);
            await _repository.Save();
            var respuesta = MapModels.FormatoMapFromDTO(sol);
            return respuesta;
        }

        public bool ValidateAdd(FormatoDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(FormatoDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
