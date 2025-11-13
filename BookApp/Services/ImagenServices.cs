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
    public class ImagenServices : IComonServices<ImagenesDTO>
    {
        private readonly Irepository<BaImagenes> _irepository;
        private readonly ICodeGenerator<BaImagenes> _codigo;

        public List<string> Errors => throw new NotImplementedException();

        public ImagenServices(Irepository<BaImagenes> irepository, ICodeGenerator<BaImagenes> codigo)
        {
            _irepository = irepository;
            _codigo = codigo;
        }
        public async Task<IEnumerable<ImagenesDTO>> Get()
        {
            var solic = await _irepository.Get();
            return solic.Select(MapModels.ImagenesMapFromDTO);
        }

        public async Task<ImagenesDTO> GetById(int id)
        {
            var solicitud = await _irepository.GetById(id);
            if (solicitud == null) return null;
            var respuesta = MapModels.ImagenesMapFromDTO(solicitud);
            return respuesta;
        }
        public async  Task<ImagenesDTO> Add(ImagenesDTO newImagenesDTO)
        {
            var code = await _codigo.GenerateAsync("I", i=>i.ImagenCode);

            if (newImagenesDTO == null ) return null;
            var solicitud = MapModels.ImagenesMapToEntity(newImagenesDTO);
            solicitud.ImagenCode = code;

            _irepository.Add(solicitud);

            await _irepository.Save();

            var respuesta = MapModels.ImagenesMapFromDTO(solicitud);
            return respuesta;
        }

        public async Task<ImagenesDTO> Delete(int id)
        {
            var solicitud = await _irepository.GetById(id);
            if (solicitud == null) return null;
            _irepository.Delete(solicitud);
            await _irepository.Save();
            var respuesta = MapModels.ImagenesMapFromDTO(solicitud);
            return respuesta;
        }


        public async Task<ImagenesDTO> Update(int id, ImagenesDTO imagenesDTO)
        {
            var solicitud = await _irepository.GetById(id);
            if (solicitud == null) return null;
            solicitud.ImagenCode = imagenesDTO.ImagenCode;
            solicitud.ImagenDescripcion = imagenesDTO.ImagenDescripcion;
            solicitud.EditedDate = DateTime.Now;
            solicitud.CreatedDate = imagenesDTO.CreatedDate;
            solicitud.DeletedDate = imagenesDTO.DeletedDate;
            solicitud.BaBook_Id = imagenesDTO.BaBook_Id;
            solicitud.ImagenName = imagenesDTO.ImagenName;
            solicitud.ImagenTypo = imagenesDTO.ImagenTypo;
            _irepository.Update(solicitud);
            await _irepository.Save();

            var respuesta = MapModels.ImagenesMapFromDTO(solicitud);
            return respuesta;
        }

        public bool ValidateAdd(ImagenesDTO dto)
        {
            throw new NotImplementedException();
        }

        public bool ValidateUpdate(ImagenesDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
