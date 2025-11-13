using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaAutors
    {
        [Key]
        public int AutorsId { get; set; }
        public string AutorsCode { get; set; }
        public int BooksId {  get; set; }
        public int PersonId { get; set; }
        public int ResumenId { get; set; }
        public string AutorsPhotoUrl { get; set; }
        public string AutorWweb {  get; set; }
        public string AutorBiography { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }

        // RELACIONES

        [ForeignKey(nameof(PersonId))]
        public BaPerson AutorPerson { get; set; }



    }
}
