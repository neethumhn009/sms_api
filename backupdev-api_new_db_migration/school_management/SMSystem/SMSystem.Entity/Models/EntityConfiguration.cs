
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class EntityConfiguration
    {
        public int Id { get; set; }
        public EntityTypeEnum EntityType { get; set; }
        public string Prefix { get; set; } = string.Empty;  // e.g., "STU"
        public int StartNumber { get; set; }                // e.g., 1000
        public int NumberOfDigits { get; set; }             // e.g., 4
    }
}
