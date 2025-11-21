using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcTemplateImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("SpcTemplate")]
        public int TemplateId { get; set; }

        public string? AffLogo { get; set; }

        // Navigation 
        public virtual SpcTemplate? SpcTemplate { get; set; }
    }
}
