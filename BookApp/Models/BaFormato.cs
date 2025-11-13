using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaFormato
    {
        public int Id { get; set; }
        public string FormatoCode { get; set; }
        public string FormatoName { get; set; }
        public int BaBook_Id { get; set; }
        public string FormatoDescripcion { get;set; }
        public string FormatoExtension { get;set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(BaBook_Id))]
        public BaBooks BookFormato { get; set; }
    }
}
