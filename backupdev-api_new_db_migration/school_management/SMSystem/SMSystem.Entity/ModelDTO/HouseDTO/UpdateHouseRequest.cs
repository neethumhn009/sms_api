namespace SMSystem.Entity.ModelDTO.HouseDTO
{
    public class UpdateHouseRequest
    {
        public required int houseId { get; set; }
        public required string HouseName { get; set; }
        public required string HouseColor { get; set; }
    }
}