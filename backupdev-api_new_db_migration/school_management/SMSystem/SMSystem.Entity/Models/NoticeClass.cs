using SMSystem.Entity.CustomValidations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class NoticeClass
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Notice")]
        [Required(ErrorMessage = "NoticeId is required.")]
        public int NoticeId { get; set; }
        public Notice Notice { get; set; }

        [ForeignKey("Classes")]
        [RequiredNonEmptyList(ErrorMessage = "Class Id can't be null ")]
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        //navigation property
        public Class Class { get; set; }
    }
}
