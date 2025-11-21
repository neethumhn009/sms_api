using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeFineTransaction : BaseEntity
    {
        public string? TransactionFineId { get; set; }
        public int FeeTransactionHeaderId { get; set; }
        public string TransactionLineRule { get; set; }
        public int StudentFineId { get; set; }
        public decimal? FineAmount { get; set; }
        public decimal? FinePercentange { get; set; }
        public DateOnly FineDate {  get; set; }
        public FineStatus FineStatus { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ApplicationFrom {  get; set; }
        public DateTime? ApplicationTo { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey(nameof(StudentFineId))]
        public virtual StudentFeeFine StudentFeeFine { get; set; }
        [ForeignKey(nameof(FeeTransactionHeaderId))]
        public virtual StudentFeeTransactionHeader StudentFeeTransactionHeader { get; set; }

    }
}
