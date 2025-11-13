using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaEditoriales
    {
        [Key]
        public int Id { get; set; }
        public string EditorialCode { get; set; }
        public int BaBook_Id { get;set;}
        public string EditorialName { get; set; }
        public string EditorialWeb { get; set; }
        public string EditorialCountry { get; set; }
        public string EditorialCity { get; set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(BaBook_Id))]
        public BaBooks BooksEditorial { get; set; }

    }
}
