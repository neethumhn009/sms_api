using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class ExtraFee
    {
        [Key]
        public int ExtraFeeId { get; set; }
        public string? FeeName { get; set; }
        public decimal FeeAmount { get; set; }
        public string? Description { get; set; }

        [ForeignKey("FeeType")]
        public int FeeTypeId { get; set; }
        public virtual FeeType FeeType { get; set; } = null!;


    }
}
