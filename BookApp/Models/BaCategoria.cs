using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaCategoria
    {
        [Key]
        public int Id { get; set; }
        public string CategoriaCode { get; set; }
        public int BaBook_Id { get; set; }
        public string CategoriaName { get; set; }
        public string CategoriaDescripcion { get; set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(BaBook_Id))]
        public BaBooks BookCategoria { get; set; }
    }
}
