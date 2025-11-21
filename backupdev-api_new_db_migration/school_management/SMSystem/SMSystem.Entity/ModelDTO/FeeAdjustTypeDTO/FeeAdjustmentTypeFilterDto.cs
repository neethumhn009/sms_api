using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO
{
    public class FeeAdjustmentTypeFilterDto
    {
        public int? Id { get; set; }
        public FeeAdjustType? Type { get; set; }
        public bool? IsActive { get; set; }
    }
}
