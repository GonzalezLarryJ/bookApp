using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaResumen
    {
        [Key]
        public int ResumenId { get; set; }
        public string ResumeCode { get; set; }
        public string ResumenName { get; set; }
        public int BookId { get; set; }
        public string ResumenContents { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONEs

        [ForeignKey(nameof(BookId))]
        public BaBooks ResumenBook { get; set; }


    }
}
