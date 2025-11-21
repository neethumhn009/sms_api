namespace SMSystem.Entity.ModelDTO.HouseDTO
{
    public class CreateHouseRequest
    {
        public required string HouseName { get; set; }
        public required string HouseColor { get; set; }
        public required int SchoolId { get; set; }
    }
}