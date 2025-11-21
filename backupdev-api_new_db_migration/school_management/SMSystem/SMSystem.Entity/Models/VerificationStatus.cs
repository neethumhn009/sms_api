using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    public class VerificationStatus
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public required string FieldName { get; set; } // e.g., "FirstName", "AadhaarNumber"
        public bool IsVerified { get; set; } = false;
        public string? VerifiedByAdminId { get; set; }
        public DateTime VerifiedDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual Applicationuser User { get; set; }
    }
}