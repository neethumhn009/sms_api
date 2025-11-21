using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcTemplate
    {
        [Key]
        public int TemplateId { get; set; }

        [Required]
        [StringLength(255)]
        public string TemplateTitle { get; set; } = null!;

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        [Required]
        [StringLength(1000)]
        public string PrimaryText { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        public string SecondaryText { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string ReportTitle { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string RankBadgeText { get; set; } = null!;

        public bool? Cognitive { get; set; }
        public bool? Competency { get; set; }
        public bool? Remarks { get; set; }
        public bool? Signature { get; set; }

        [StringLength(1000)]
        public string? FooterText { get; set; }
        public TemplateStatus? Status  { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual School? School { get; set; }
 

        public virtual ICollection<SpcTemplateImage>? TemplateImages { get; set; }
        public virtual ICollection<SpcClassTemplate>? ClassTemplates { get; set; }
        public virtual ICollection<SpcStudentProgressResultRemark>? SpcStudentProgressResultRemarks { get; set; }
        public virtual ICollection<SpcCompetencySection>? SpcCompetencySections { get; set; }
        public virtual ICollection<SpcCognitiveSection>? SpcCognitiveSections { get; set; }
        public virtual ICollection<SpcCompetencyGrade>? SpcCompetencyGrades { get; set; }
        public virtual ICollection<SpcCompetencyTerm>? SpcCompetencyTerms { get; set; }

    }
}
