using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApp.Models
{
    public class BaUser
    {
        [Key]
        public int BaUser_Id { get; set; }
        public string BaUser_Rol { get; set; }
        public string BaUser_Description { get; set; }

        public int BaPerson_Id { get; set; }

        [ForeignKey(nameof(BaPerson_Id))]
        public BaPerson Person { get; set; }
    }
}
