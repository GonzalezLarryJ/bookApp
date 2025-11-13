using System.ComponentModel.DataAnnotations;

namespace BookApp.Models
{
    public class BaPerson
    {
        [Key]
        public int BaPerson_Id{ get; set; }
        public string BaPerson_code { get; set; }
        public string BaPerson_name { get;set; }
        public string BaPerson_profesion { get; set; }
        public string BaPerson_direction { get; set; }

    }
}
