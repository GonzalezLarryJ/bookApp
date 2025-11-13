namespace BookApp.DTO_s
{
    public class BookDTO
    {
        public int BaBook_Id { get; set; }
        public string BaBook_Code { get; set; }
        public string BaBook_Name { get; set; }
        public string BaBook_description { get; set; }
        public string BaBook_pageNumber { get; set; }
        public string BaBook_Language { get; set; }
        public int BaBook_active { get; set; }
        public int BaBook_visible { get; set; }
        public DateOnly BaBook_publisher { get; set; }
        public string BaBook_Where_buy_Url { get; set; }

        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
