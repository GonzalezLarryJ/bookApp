using System.ComponentModel.DataAnnotations;

namespace BookApp.DTO_s
{
    public class UsuarioLoginDTO
    {
        [Required(ErrorMessage ="El usuario es necesario")]
        public string NombreUsuario { get; set; }

        [Required (ErrorMessage  ="El password es necesario")]
        public string Password { get; set; }
    }
}
