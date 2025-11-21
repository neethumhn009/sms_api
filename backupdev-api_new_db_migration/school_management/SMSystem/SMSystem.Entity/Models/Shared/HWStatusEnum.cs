using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Shared
{
    public enum HWStatusEnum
    {
        
        Pending,
        Submitted,
        
        
       
    }
    public enum Reviewstatus
    {   
        Approved=0,
        CorrectionRequired=1
    }
    public enum submitmode
    {
        online=0,
        offline=1
    }
}
