namespace BookApp.DTO_s
{
    public class AutorCreateDTO
    {
        public int AutorsId { get; set; }
        public string AutorsCode { get; set; }
        public int BooksId { get; set; }
        public int PersonId { get; set; }
        public int ResumenId { get; set; }
        public string AutorsPhotoUrl { get; set; }
        public string AutorWweb { get; set; }
        public string AutorBiography { get; set; }

        public DateTime CreatedDate { get; set; }=new DateTime();
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
