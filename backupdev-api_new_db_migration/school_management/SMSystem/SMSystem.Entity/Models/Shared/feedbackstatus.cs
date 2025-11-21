using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Shared
{
    public enum feedbackstatus
    {
        Pending,
        Inprogress,
        UnderReview,
        Resolved
    }
    public enum category
    {
        Academics,
        Transportation,
        Students,
        Teachers,
        Staffs,
        Fee,
        Facilities,
        Communication,
        Extracurricularactivities,
        MobileApp,
    }
    public enum transportfeedbackcategory
    {
        Safety,
        Assistance,
        Driving,
        TimeManagement
    }
}
