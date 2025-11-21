using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeCategoryDTO
{
    public class UpdateFeeCategoryRequest
    {
        public required int Id { get; set; }
        [Required(ErrorMessage = "CategoryName is required.")]
        [StringLength(100, ErrorMessage = "CategoryName cannot exceed 100 characters.")]
        [DefaultValue("Tuition Fee")]
        public required string CategoryName { get; set; }
        [DefaultValue(1)]
        public FeeCategoryType FeeCategoryType { get; set; }
        public string? Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "SchoolId is required.")]
        public required int SchoolId { get; set; }
        [DefaultValue(true)]
        public bool IsActive { get; set; } = true;
        [DefaultValue(false)]
        public bool Optional { get; set; } = false;
    }
}

