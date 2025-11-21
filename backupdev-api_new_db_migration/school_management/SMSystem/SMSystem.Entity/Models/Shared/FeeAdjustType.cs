using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Shared
{
    public enum FeeAdjustType
    {
        Discount = 1,
        Waiver = 2,
        Correction = 3,
        ExtraCharge = 4,
        RoundOff = 5
    }
}
