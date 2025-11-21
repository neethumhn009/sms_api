using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO
{
    public class CreateFeeAdjustTypeDto
    {
        public FeeAdjustType FeeAdjustment { get; set; }
        public string FeeAdjustmentNature { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
