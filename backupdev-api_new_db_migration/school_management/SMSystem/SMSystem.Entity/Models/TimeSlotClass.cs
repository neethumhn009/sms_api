using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TimeSlotClass
    {
        public int TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; }

        public int ClassId { get; set; }
        public Class Class { get; set; }
    }
}
