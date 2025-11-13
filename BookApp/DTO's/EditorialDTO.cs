namespace BookApp.DTO_s
{
    public class EditorialDTO
    {
        public int Id { get; set; }
        public string EditorialCode { get; set; }
        public int BaBook_Id { get; set; }
        public string EditorialName { get; set; }
        public string EditorialWeb { get; set; }
        public string EditorialCountry { get; set; }
        public string EditorialCity { get; set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
