using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class DeleteUserRequest
    {
        [Required]
        [Display(Name = "User ID")]
        public required Guid Id { get; set; }

        [Display(Name = "Reason for Deletion")]
        [StringLength(500, ErrorMessage = "Reason for deletion cannot exceed 500 characters")]
        public string? Reason { get; set; }

        [Display(Name = "Confirm Deletion")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must confirm the deletion")]
        public bool ConfirmDeletion { get; set; }
    }
}