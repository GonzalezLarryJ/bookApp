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
    public class BookServices : IComonServices<BookDTO>
    {

        private readonly Irepository<BaBooks> _repository;
        private readonly ICodeGenerator<BaBooks> _numerar;

        public List<string> Errors {get;}

        public BookServices( Irepository<BaBooks> repository, ICodeGenerator<BaBooks> numerar)
        {
         _numerar = numerar;
         _repository = repository;
         Errors = new List<string>();
        }

        public async Task<IEnumerable<BookDTO>> Get()
        {
            var libros = await _repository.Get();
            return libros.Select(MapModels.BookMapFromDTO);
        }

        public async Task<BookDTO> GetById(int id)
        {
            var encuentra = await _repository.GetById(id);
            if (encuentra == null) return null;
            var respuesta = MapModels.BookMapFromDTO(encuentra);
            return respuesta;
        }

        public async Task<BookDTO> Add(BookDTO dto)
        {
            var code = await _numerar.GenerateAsync("B", b => b.BaBook_Code);

            var solicitud = MapModels.BookMapToEntity(dto);
            solicitud.BaBook_Code = code;
            //solicitud.BaBook_Code = dto.BaBook_Code ?? "AUTO";
            solicitud.CreatedDate = DateTime.Now;
            solicitud.EditedDate = DateTime.Now;

            _repository.Add(solicitud);
            await _repository.Save();
            var respuesta = MapModels.BookMapFromDTO(solicitud);
            return respuesta;
        }

        public async Task<BookDTO> Update(int id, BookDTO dto)
        {
            var consulta = await _repository.GetById(id);
            if (consulta == null) return null;
            consulta.BaBook_pageNumber = dto.BaBook_pageNumber;
            consulta.BaBook_Name = dto.BaBook_Name;
            consulta.BaBook_publisher = dto.BaBook_publisher;
            consulta.BaBook_active = dto.BaBook_active;
            consulta.BaBook_Code = dto.BaBook_Code;
            consulta.BaBook_Id = dto.BaBook_Id;
            consulta.BaBook_description = dto.BaBook_description;
            consulta.BaBook_Language = dto.BaBook_Language;
            consulta.BaBook_visible = dto.BaBook_visible;
            consulta.BaBook_Where_buy_Url = dto.BaBook_Where_buy_Url;
            consulta.EditedDate = dto.EditedDate;
            _repository.Update(consulta);
            await _repository.Save();
            var respuesta  = MapModels.BookMapFromDTO(consulta);
            return respuesta;
        }

        public async Task<BookDTO> Delete(int id)
        {
            var buscador = await _repository.GetById(id);
            if (buscador == null) return null;
            _repository.Delete(buscador);
            await _repository.Save();
            var respuesta = MapModels.BookMapFromDTO(buscador);
            return respuesta;
        }

        public bool ValidateAdd(BookDTO dto)
        {
            if(_repository.Search(b => b.BaBook_Name.ToLower() == dto.BaBook_Name.ToLower()).Any())
            {
                Errors.Add("Ya existe un libro con este nombre");
                return false;
            }
            return true;
        }

        public bool ValidateUpdate(BookDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
