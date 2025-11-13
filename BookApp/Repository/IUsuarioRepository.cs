using BookApp.DTO_s;
using BookApp.Models;

namespace BookApp.Repository
{
    public interface IUsuarioRepository
    {
        ICollection<Usuario> GetUsuarios();
        Usuario GetUsuario(int usuario);
        bool IsUniqueUsuario(string usuario);

        Task<UsuarioLoginREspuestaDTO> Login(UsuarioLoginDTO usuarioDTO);
        Task<Usuario> Registro(UsuarioRegistroDTO usuarioRegistroDTO);
    }
}
