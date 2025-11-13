namespace BookApp.DTO_s
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string CategoriaCode { get; set; }
        public int BaBook_Id { get; set; }
        public string CategoriaName { get; set; }
        public string CategoriaDescripcion { get; set; }
        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
