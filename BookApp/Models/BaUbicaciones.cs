using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaUbicaciones
    {
        [Key]
        public int Id { get; set; }
        public string ubicacionesCode { get; set; }
        public int BaBook_Id { get; set; }
        public string UbicacionesRuta {  get; set; }
        public string ubicacioneDescripcion {  get; set; }
        
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(BaBook_Id))]
        public BaBooks BookUbicaciones { get; set; }
    }
}
