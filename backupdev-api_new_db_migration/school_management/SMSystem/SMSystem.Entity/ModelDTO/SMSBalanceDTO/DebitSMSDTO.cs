using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SMSBalanceDTO
{
    public class DebitSMSDTO
    {
        [Required(ErrorMessage = "School ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "School ID must be a positive integer.")]
        public int SchoolId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        [StringLength(200, ErrorMessage = "Purpose cannot exceed 200 characters.")]
        public string? Purpose { get; set; }

        [StringLength(50, ErrorMessage = "Recipient Type cannot exceed 50 characters.")]
        public string? RecipientType { get; set; }

        [StringLength(100, ErrorMessage = "Recipient ID cannot exceed 100 characters.")]
        public string? RecipientId { get; set; }

        [StringLength(500, ErrorMessage = "Message Content cannot exceed 500 characters.")]
        public string? MessageContent { get; set; }
    }
}
