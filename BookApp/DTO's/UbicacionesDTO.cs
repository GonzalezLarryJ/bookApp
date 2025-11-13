namespace BookApp.DTO_s
{
    public class UbicacionesDTO
    {
        public int Id { get; set; }
        public string ubicacionesCode { get; set; }
        public int BaBook_Id { get; set; }
        public string UbicacionesRuta { get; set; }
        public string ubicacioneDescripcion { get; set; }

        // TRACKING
        public DateTime CreatedDate { get; set; }
        public DateTime EditedDate { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
