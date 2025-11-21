using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceTrackerDto
{
    public record class AttendanceTrackerDto(
        int StudentId,
        int AttendanceStatus,
        DateTime AttendanceDate,
        TimeSpan? CheckInTime,
        TimeSpan? CheckOutTime
    );
}
