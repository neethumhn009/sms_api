using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.CustomValidations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class NoticeRecipient
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Notice")]
        [Required(ErrorMessage = "NoticeId is required.")]
        public int NoticeId { get; set; }
        public Notice Notice { get; set; }

        [ForeignKey("IdentityRole")]
        [RequiredNonEmptyList(ErrorMessage = "Recipient details can't be null ")]
        public string RoleId { get; set; } 
        public string? RoleName { get; set; }
        //navigation property
        public IdentityRole Role { get; set; }

    }
}
