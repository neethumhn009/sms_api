using System;

namespace SMSystem.Entity.ModelDTO.VerifyDTO
{
    public class VerifyFieldDto
    {
        public required string UserId { get; set; }
        public required string FieldName { get; set; }
        public bool IsVerified { get; set; }
    }
}