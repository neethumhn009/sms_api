
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Entity.ModelDTO.RfidDTO
{
    public class RfidAssignmentResponse
    {
        public int Id { get; set; }
        public long RfidId { get; set; }
        public string PersonId { get; set; } = string.Empty;
        public PersonType PersonType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}