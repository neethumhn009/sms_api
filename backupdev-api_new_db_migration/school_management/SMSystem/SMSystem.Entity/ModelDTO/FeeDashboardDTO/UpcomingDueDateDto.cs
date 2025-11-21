using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class UpcomingDueDateDto
    {
        public string Category { get; set; }
        public int DueDate { get; set; }
        public decimal Amount { get; set; }
        public int StudentCount { get; set; }
        public string Status { get; set; } 
    }
}
