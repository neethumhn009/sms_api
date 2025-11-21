using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Shared
{
    public enum ApplicationStatus
    {
        Pending = 0,        // Payment not done yet
        Applied = 1,        // Application fee paid, application submitted
        Shortlisted = 2,
        Rejected = 3,
        Scheduled = 4,
        //Completed = 5,
        Pass = 6,
        Failed = 7
    }
}
