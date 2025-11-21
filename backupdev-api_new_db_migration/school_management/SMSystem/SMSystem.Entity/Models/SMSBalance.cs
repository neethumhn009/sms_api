using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SMSBalance : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        public int SchoolId { get; set; }
        public virtual School School { get; set; }

        public int TotalRecharged { get; set; }
        public int TotalUsed { get; set; }
        public int AvailableBalance { get; set; }

        public DateTime? LastRechargeDate { get; set; }
        public DateTime? LastUsedDate { get; set; }
        public virtual ICollection<SMSUsageLog> SMSUsageLog { get; set; }

    }
}
