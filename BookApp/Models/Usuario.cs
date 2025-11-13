using System.ComponentModel.DataAnnotations;

namespace BookApp.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string NombreUsuario { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
