using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeCategoryDTO
{
    public class FeeCategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public FeeCategoryType Type { get; set; }
        public string CategoryType { get; set; }
        public string? Description { get; set; } 
        public required int SchoolId { get; set; }
        public string? School { get; set; }
        public bool IsActive { get; set; }
        public bool Optional { get; set; }
    }   
}

