using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class AuthorizeRFIDResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public int DeviceRFIDId { get; set; }
        public int AuthorizedCount { get; set; }
        public string? FileUpload { get; set; }

        public List<string> SkippedRFIDs { get; set; } = new();

    }
}
