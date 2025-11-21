using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExtraFeeDTO
{
    public class CreateExtraFeeDTO
    {
        [Required]
        public string? FeeName { get; set; }
        [Required]
        public decimal FeeAmount { get; set; }
        public string? Description { get; set; }
        [Required]
        public int FeeTypeId { get; set; }
    }
}
