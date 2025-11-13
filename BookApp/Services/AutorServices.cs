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
    public class AutorServices : IComonServices<AutorDTO>
    {
        public List<string> Errors { get; }

        private readonly Irepository<BaAutors> _repo;
        private readonly ICodeGenerator<BaAutors> _codeGen;
        public AutorServices( Irepository<BaAutors> repo, ICodeGenerator<BaAutors> codeGen)
        {
          
            _repo = repo;
            _codeGen = codeGen;
            Errors = new List<string>();
        }
        public async Task<IEnumerable<AutorDTO>> Get() 
        {
            var autores = await _repo.Get();
            return autores.Select(MapModels.AutorsMapFromDto);
        }

        public async Task<AutorDTO> GetById(int id)
        {
            var autor = await _repo.GetById(id);
            if (autor == null) return null;
            var respuesta = MapModels.AutorsMapFromDto(autor);
            return respuesta; 
        }

        public async Task<AutorDTO> Add(AutorDTO dto)
        {
            var code = await _codeGen.GenerateAsync("A", a => a.AutorsCode);

            var solicitud = MapModels.AutorsMapToEntity(dto);
            solicitud.AutorsCode = code;
            _repo.Add(solicitud);
            await _repo.Save();
            var respuesta = MapModels.AutorsMapFromDto(solicitud);
            return respuesta;
        }
        public async Task<AutorDTO> Update(int id, AutorDTO dto)
        {
            
            
            var resp = await _repo.GetById(id); 
            if (resp == null) return null;

            resp.DeletedDate = dto.DeletedDate;
            resp.EditedDate = dto.EditedDate;
            resp.CreatedDate = DateTime.Now;
            resp.AutorBiography = dto.AutorBiography;
            resp.AutorWweb = dto.AutorWweb;
            resp.AutorsPhotoUrl = dto.AutorsPhotoUrl;
            resp.AutorsCode = dto.AutorsCode;
            resp.BooksId = dto.BooksId;
            resp.PersonId = dto.PersonId;
            resp.ResumenId = dto.ResumenId;
           
            _repo.Update(resp);
            await _repo.Save();

            var dto2 = MapModels.AutorsMapFromDto(resp);
            return dto2;
        }

        public async Task<AutorDTO> Delete(int id)
        {
            
            var solicitud = await _repo.GetById(id);

            if (solicitud == null)return null;
           

            _repo.Delete(solicitud);
            await _repo.Save();

            var resultado = MapModels.AutorsMapFromDto(solicitud);
            return resultado;
        }

        public bool ValidateAdd(AutorDTO dto)
        {
            if(_repo.Search(b=>b.PersonId == dto.PersonId).Count() < 1)
            {
                Errors.Add("No puede existir un autor datos de una persona");
                return false;
            }
            return true;
        }

        public bool ValidateUpdate(AutorDTO dto)
        {
            if (_repo.Search(b => b.PersonId == dto.PersonId).Count() < 1)
            {
                Errors.Add("Los autores deben tener datos de una persona");
                return false;
            }
            return true;
        }
    }
}
