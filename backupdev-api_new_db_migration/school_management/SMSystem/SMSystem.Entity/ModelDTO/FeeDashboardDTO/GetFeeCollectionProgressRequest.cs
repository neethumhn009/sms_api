using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class GetFeeCollectionProgressRequest
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public  FeeCollectionViewType ViewType { get; set; } 
        public FeeCategoryType? FeeType { get; set; } 
        public int? ClassId { get; set; }
        public int? CategoryId { get; set; }
    }
}
