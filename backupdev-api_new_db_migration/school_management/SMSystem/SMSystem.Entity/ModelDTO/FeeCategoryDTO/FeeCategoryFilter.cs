using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeCategoryDTO
{
    public class FeeCategoryFilter
    {
        public int? Id { get; set; }
        public bool? Optional { get; set; }
        public FeeCategoryType? FeeCategoryType { get; set; }
        public string? CategoryName { get; set; }
        public bool? IsActive { get; set; }
    }
}
