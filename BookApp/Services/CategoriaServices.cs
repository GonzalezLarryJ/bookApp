using BookApp.Data;
using BookApp.DTO_s;
using BookApp.IServces;
using BookApp.Mapper;
using BookApp.Models;
using BookApp.Repository;
using BookApp.Servces;

namespace BookApp.Services
{
    public class CategoriaServices : IComonServices<CategoriaDTO>
    {
        
        private readonly Irepository<BaCategoria> _repo;
        private readonly ICodeGenerator<BaCategoria> _numerar;

        public List<string> Errors => throw new NotImplementedException();

        public CategoriaServices(Irepository<BaCategoria> repo, ICodeGenerator<BaCategoria> numerar)
        {
            _repo = repo;
            _numerar = numerar;
        }

        public async Task<IEnumerable<CategoriaDTO>> Get()
        {
            var sol = await _repo.Get();
            return sol.Select(MapModels.CategoriaMapFromDTO);
        }

        public async Task<CategoriaDTO> GetById(int id)
        {
            var sol = await _repo.GetById(id);
            if (sol == null) return null;
            var resp = MapModels.CategoriaMapFromDTO(sol);
            return resp;
        }

        public async Task<CategoriaDTO> Add(CategoriaDTO dto)
        {
            var code = await _numerar.GenerateAsync("C", c => c.CategoriaCode);
            var sol = MapModels.CategoriaMapToEntity(dto);
            sol.CategoriaCode = code;
            if (sol == null) return null;
            _repo.Add(sol);
            await _repo.Save();
            var resp = MapModels.CategoriaMapFromDTO(sol);
            return resp;
        }

       
    
        public async Task<CategoriaDTO> Update(int id, CategoriaDTO dto)
        {
            var solic = await _repo.GetById(id);
            if (solic == null) return null;
            solic.EditedDate = DateTime.Now;
            solic.DeletedDate = dto.DeletedDate;
            solic.CreatedDate = DateTime.Now;
            solic.CategoriaDescripcion = dto.CategoriaDescripcion;
            solic.BaBook_Id = dto.BaBook_Id;
            solic.CategoriaCode = dto.CategoriaCode;
            solic.CategoriaName = dto.CategoriaName;

            _repo.Update(solic);
            await _repo.Save();
            var resp = MapModels.CategoriaMapFromDTO(solic);
            return resp;
        }


        public async Task<CategoriaDTO> Delete(int id)
        {
            var solic = await _repo.GetById(id);
            if (solic == null) return null;
            _repo.Delete(solic);
            await _repo.Save();
            var resp = MapModels.CategoriaMapFromDTO(solic);
            return resp;
        }

        public bool ValidateAdd(CategoriaDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(CategoriaDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
