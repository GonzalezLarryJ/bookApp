using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaImagenes
    {
        [Key]
        public int Id { get; set; }
        public string ImagenCode { get; set; }
        public int BaBook_Id { get; set; }
        public string ImagenName { get; set; }
        public string ImagenDescripcion { get; set; }
        public string ImagenTypo { get; set; }
        public string ImagenUrl { get; set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(BaBook_Id))]
        public BaBooks BookImagenes { get; set; }
    }
}
