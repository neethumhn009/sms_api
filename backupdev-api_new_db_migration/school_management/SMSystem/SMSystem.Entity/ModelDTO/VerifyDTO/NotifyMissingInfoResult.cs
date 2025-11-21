using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.VerifyDTO
{
    public class NotifyMissingInfoResult
    {
        public int Attempted { get; set; }
        public int Notified { get; set; }
        public int SkippedNoMissingData { get; set; }
        public int SkippedNoOfficialEmail { get; set; }
        public List<string> FailedUsers { get; set; } = new();
    }
}

