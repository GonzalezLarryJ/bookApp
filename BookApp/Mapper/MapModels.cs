using BookApp.DTO_s;
using BookApp.Models;

namespace BookApp.Mapper
{
    public class MapModels
    {
        //Autors
        public static AutorDTO AutorsMapFromDto(BaAutors autors)
        {
            return new AutorDTO()
            {
                AutorsId = autors.AutorsId,
                AutorsPhotoUrl = autors.AutorsPhotoUrl,
                AutorWweb = autors.AutorWweb,
                AutorBiography = autors.AutorBiography,
                AutorsCode = autors.AutorsCode,
                BooksId = autors.BooksId,
                CreatedDate = autors.CreatedDate,
                DeletedDate = autors.DeletedDate,
                EditedDate = autors.EditedDate,
                ResumenId = autors.ResumenId,
                PersonId = autors.PersonId
            };
        }

        // DTO → Entidad
        public static BaAutors AutorsMapToEntity(AutorDTO dto)
        {
            return new BaAutors()
            {
                AutorsId = dto.AutorsId,
                AutorsPhotoUrl = dto.AutorsPhotoUrl,
                AutorWweb = dto.AutorWweb,
                AutorBiography = dto.AutorBiography,
                AutorsCode = dto.AutorsCode,
                BooksId = dto.BooksId,
                CreatedDate = dto.CreatedDate,
                DeletedDate = dto.DeletedDate,
                EditedDate = dto.EditedDate,
                ResumenId = dto.ResumenId,
                PersonId = dto.PersonId
            };
        }

        //Resumen
        public static ResumenDTO ResumenMapFromDto(BaResumen dto)
        {
            return new ResumenDTO()
            {
                ResumenId = dto.ResumenId,
                BookId = dto.BookId,
                CreatedDate = dto.CreatedDate,
                DeletedDate = dto.DeletedDate,
                EditedDate = dto.EditedDate,
                ResumeCode = dto.ResumeCode,
                ResumenName = dto.ResumenName,
                ResumenContents = dto.ResumenContents
            };
        }

        //DTO → Resumen
        public static BaResumen ResumenMapToEntity(ResumenDTO dto)
        {
            return new BaResumen()
            {
                ResumenId = dto.ResumenId,
                BookId = dto.BookId,
                CreatedDate = dto.CreatedDate,
                DeletedDate = dto.DeletedDate,
                EditedDate = dto.EditedDate,
                ResumeCode = dto.ResumeCode,
                ResumenName = dto.ResumenName,
                ResumenContents = dto.ResumenContents
            };
        }

        //Editoriales
        public static EditorialDTO EditorialMapFromDTO(BaEditoriales baEditoriales)
        {
            return new EditorialDTO()
            {
                BaBook_Id = baEditoriales.BaBook_Id,
                CreatedDate = baEditoriales.CreatedDate,
                DeletedDate = baEditoriales.DeletedDate,
                EditedDate = baEditoriales.EditedDate,
                EditorialCity = baEditoriales.EditorialCity,
                EditorialCode = baEditoriales.EditorialCode,
                EditorialCountry = baEditoriales.EditorialCountry,
                EditorialName = baEditoriales.EditorialName,
                EditorialWeb = baEditoriales.EditorialWeb,
                Id = baEditoriales.Id
            };
        }

        // DTO → Editoriales
        public static BaEditoriales EditorialMapToEntity(EditorialDTO editorialDTO)
        {
            return new BaEditoriales()
            {
                Id = editorialDTO.Id,
                CreatedDate = editorialDTO.CreatedDate,
                EditedDate = editorialDTO.EditedDate,
                BaBook_Id = editorialDTO.BaBook_Id,
                EditorialWeb = editorialDTO.EditorialWeb,
                EditorialName = editorialDTO.EditorialName,
                DeletedDate = editorialDTO.DeletedDate,
                EditorialCity = editorialDTO.EditorialCity,
                EditorialCountry = editorialDTO.EditorialCountry,
                EditorialCode = editorialDTO.EditorialCode,
            };
        }

        //Ubicaciones
        public static BaUbicaciones UbicacionesMapToEntity(UbicacionesDTO dto)
        {
            return new BaUbicaciones()
            {
                Id = dto.Id,
                CreatedDate = dto.CreatedDate,
                EditedDate = dto.EditedDate,
                BaBook_Id = dto.BaBook_Id,
                DeletedDate = dto.DeletedDate,
                ubicacioneDescripcion = dto.ubicacioneDescripcion,
                ubicacionesCode = dto.ubicacionesCode,
                UbicacionesRuta = dto.UbicacionesRuta,
            };
        }

        // DTO -> Ubicaciones
        public static UbicacionesDTO UbicacionesMapFromDTO(BaUbicaciones ubicacioes)
        {
            return new UbicacionesDTO()
            {
                Id = ubicacioes.Id,
                DeletedDate = ubicacioes.DeletedDate,
                BaBook_Id = ubicacioes.BaBook_Id,
                CreatedDate = ubicacioes.CreatedDate,
                EditedDate = ubicacioes.EditedDate,
                ubicacioneDescripcion = ubicacioes.ubicacioneDescripcion,
                ubicacionesCode = ubicacioes.ubicacionesCode,
                UbicacionesRuta = ubicacioes.UbicacionesRuta
            };
        }

        //Imagenes
        public static BaImagenes ImagenesMapToEntity(ImagenesDTO imagenesDTO)
        {
            return new BaImagenes()
            {
                Id = imagenesDTO.Id,
                BaBook_Id = imagenesDTO.BaBook_Id,
                CreatedDate = imagenesDTO.CreatedDate,
                DeletedDate = imagenesDTO.DeletedDate,
                EditedDate = imagenesDTO.EditedDate,
                ImagenCode = imagenesDTO.ImagenCode,
                ImagenDescripcion = imagenesDTO.ImagenDescripcion,
                ImagenName = imagenesDTO.ImagenName,
                ImagenTypo = imagenesDTO.ImagenTypo,
                ImagenUrl = imagenesDTO.ImagenUrl,
            };
        }
        //DTO -> Entity
        public static ImagenesDTO ImagenesMapFromDTO(BaImagenes imagenes)
        {
            return new ImagenesDTO()
            {
                Id = imagenes.Id,
                CreatedDate = imagenes.CreatedDate,
                DeletedDate = imagenes.DeletedDate,
                EditedDate = imagenes.EditedDate,
                ImagenUrl = imagenes.ImagenUrl,
                ImagenTypo = imagenes.ImagenTypo,
                ImagenName = imagenes.ImagenName,
                BaBook_Id = imagenes.BaBook_Id,
                ImagenCode = imagenes.ImagenCode,
                ImagenDescripcion = imagenes.ImagenDescripcion
            };
        }

        //Formato
        public static BaFormato FormatoMapToEntity(FormatoDTO baFormatoDTO)
        {
            return new BaFormato()
            {
                Id = baFormatoDTO.Id,
                BaBook_Id = baFormatoDTO.BaBook_Id,
                CreatedDate = baFormatoDTO.CreatedDate,
                DeletedDate = baFormatoDTO.DeletedDate,
                EditedDate = baFormatoDTO.EditedDate,
                FormatoCode = baFormatoDTO.FormatoCode,
                FormatoDescripcion = baFormatoDTO.FormatoDescripcion,
                FormatoExtension = baFormatoDTO.FormatoExtension,
                FormatoName = baFormatoDTO.FormatoName
            };
        }

        //Formato ->DTO
        public static FormatoDTO FormatoMapFromDTO(BaFormato Formato)
        {
            return new FormatoDTO()
            {
                Id = Formato.Id,
                BaBook_Id = Formato.BaBook_Id,
                CreatedDate = Formato.CreatedDate,
                DeletedDate = Formato.DeletedDate,
                EditedDate = Formato.EditedDate,
                FormatoCode = Formato.FormatoCode,
                FormatoDescripcion = Formato.FormatoDescripcion,
                FormatoExtension = Formato.FormatoExtension,
                FormatoName = Formato.FormatoName
            };
        }

        //Categoria
        public static CategoriaDTO CategoriaMapFromDTO(BaCategoria Categoria)
        {
            return new CategoriaDTO()
            {
                Id = Categoria.Id,
                BaBook_Id = Categoria.BaBook_Id,
                CreatedDate = Categoria.CreatedDate,
                DeletedDate = Categoria.DeletedDate,
                EditedDate = Categoria.EditedDate,
                CategoriaCode = Categoria.CategoriaCode,
                CategoriaDescripcion = Categoria.CategoriaDescripcion,
                CategoriaName = Categoria.CategoriaName,
            };
        }
        //Categoria->DTO
        public static BaCategoria CategoriaMapToEntity(CategoriaDTO Categoria)
        {
            return new BaCategoria()
            {
                Id = Categoria.Id,
                BaBook_Id = Categoria.BaBook_Id,
                CreatedDate = Categoria.CreatedDate,
                DeletedDate = Categoria.DeletedDate,
                EditedDate = Categoria.EditedDate,
                CategoriaName = Categoria.CategoriaName,
                CategoriaCode= Categoria.CategoriaCode,
                CategoriaDescripcion = Categoria.CategoriaDescripcion
            };
        }

        //Book
        public static BaBooks BookMapToEntity (BookDTO Book)
        {
            return new BaBooks
            {
                BaBook_Id = Book.BaBook_Id,
                BaBook_active = Book.BaBook_active,
                BaBook_Code = Book.BaBook_Code,
                BaBook_description = Book.BaBook_description,
                BaBook_Language = Book.BaBook_Language,
                BaBook_Name = Book.BaBook_Name,
                BaBook_pageNumber = Book.BaBook_pageNumber,
                BaBook_publisher = Book.BaBook_publisher,
                BaBook_visible = Book.BaBook_visible,
                BaBook_Where_buy_Url = Book.BaBook_Where_buy_Url,
                CreatedDate = Book.CreatedDate,
                DeletedDate = Book.DeletedDate,
                EditedDate = Book.EditedDate,
            };
        }

        //Book -> DTO

        public static BookDTO BookMapFromDTO(BaBooks baBook)
        {
            return new BookDTO
            {
                BaBook_Id = baBook.BaBook_Id,
                BaBook_active = baBook.BaBook_active,
                BaBook_Code = baBook.BaBook_Code,
                BaBook_description = baBook.BaBook_description,
                BaBook_Language = baBook.BaBook_Language,
                BaBook_Name = baBook.BaBook_Name,
                BaBook_pageNumber = baBook.BaBook_pageNumber,
                BaBook_publisher = baBook.BaBook_publisher,
                BaBook_visible = baBook.BaBook_visible,
                BaBook_Where_buy_Url = baBook.BaBook_Where_buy_Url,
                CreatedDate = baBook.CreatedDate,
                DeletedDate = baBook.DeletedDate,
                EditedDate = baBook.EditedDate,

            };
        }

        // Person
        public static BaPerson PersonMapToEntity(PersonDTO person)
        {
            return new BaPerson
            {
                BaPerson_code = person.BaPerson_code,
                BaPerson_direction = person.BaPerson_direction,
                BaPerson_Id = person.BaPerson_Id,
                BaPerson_name = person.BaPerson_name,
                BaPerson_profesion = person.BaPerson_profesion,
            };
        }

        //Person -> DTO
        public static PersonDTO PersonMapFromDTO(BaPerson person)
        {
            return new PersonDTO
            {
                BaPerson_code = person.BaPerson_code,
                BaPerson_direction = person.BaPerson_direction,
                BaPerson_Id = person.BaPerson_Id,
                BaPerson_name = person.BaPerson_name,
                BaPerson_profesion = person.BaPerson_profesion,
            };
        }

        //User
        public static BaUser UserMapToEntity(UserDTO user)
        {
            return new BaUser
            {
                
                BaPerson_Id = user.BaPerson_Id,
                BaUser_Description = user.BaUser_Description,
                BaUser_Id = user.BaUser_Id,
                BaUser_Rol = user.BaUser_Rol
            };
        }
        public static UserDTO UserMapFromDTO( BaUser user)
        {
            return new UserDTO
            {
                BaPerson_Id = user.BaPerson_Id,
                BaUser_Description = user.BaUser_Description,
                BaUser_Id = user.BaUser_Id,
                BaUser_Rol = user.BaUser_Rol
            };
        }
    }
}
