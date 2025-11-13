using System.ComponentModel.DataAnnotations;

namespace BookApp.DTO_s
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        
        public string NombreUsuario { get; set; }
        
        public string Nombre { get; set; }
        
        public string Email { get; set; }
    }
}
