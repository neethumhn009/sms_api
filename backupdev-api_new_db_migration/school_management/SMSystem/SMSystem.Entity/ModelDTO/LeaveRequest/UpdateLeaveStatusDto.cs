using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.LeaveRequest
{
    public class UpdateLeaveStatusDto
    {
        //This Status Changing
        public LeaveRequestStatus Status { get; set; }
    }
}
