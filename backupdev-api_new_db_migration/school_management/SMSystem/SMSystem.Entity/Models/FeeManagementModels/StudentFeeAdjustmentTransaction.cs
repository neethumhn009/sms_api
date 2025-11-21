using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAdjustmentTransaction : BaseEntity
    {
        public string? TransactionAdjustId { get; set; }
        public int FeeTransactionHeaderId { get; set; }
        public string TransactionLineRule { get; set; }
        public int StudentAdjustmentId { get; set; }
        public decimal? AdjustmentAmount { get; set; }
        public decimal? AdjustmentPercentange { get; set; }
        public AdjustmentStatus AdjustmentStatus { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ApplicationFrom { get; set; }
        public DateTime? ApplicationTo { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey(nameof(StudentAdjustmentId))]
        public virtual StudentFeeAdjustmentRule StudentFeeAdjustmentRule { get; set; }
        [ForeignKey(nameof(FeeTransactionHeaderId))]
        public virtual StudentFeeTransactionHeader StudentFeeTransactionHeader { get; set; }
    }
}
