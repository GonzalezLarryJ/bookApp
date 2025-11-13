using System.ComponentModel.DataAnnotations;

namespace BookApp.DTO_s
{
    public class UsuarioRegistroDTO
    {
        [Required(ErrorMessage = "El Nombre de usuario es necesario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El nombre del usuario es necesario")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El mail es necesario")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El password es necesario")]
        public string Password { get; set; }
    }
}
