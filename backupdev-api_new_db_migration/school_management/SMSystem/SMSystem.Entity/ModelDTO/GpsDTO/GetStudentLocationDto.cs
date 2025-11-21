namespace SMSystem.Entity.ModelDTO.GpsDTO
{
    public class GetStudentLocationDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? RollNo { get; set; }
        public string ClassName { get; set; }
        public string Division { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Timestamp { get; set; }
        public string LocalTime { get; set; }
        public bool IsSwiped { get; set; }
        public string BusImie { get; set; }


    }
}
