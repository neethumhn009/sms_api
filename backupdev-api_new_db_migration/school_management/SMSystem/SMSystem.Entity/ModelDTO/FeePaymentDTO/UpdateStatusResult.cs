using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class UpdateStatusResult
    {
        public bool Success { get; set; }
        public List<int> UpdatedIds { get; set; } = new();
        public List<int> BlockedIds { get; set; } = new();
        public string Message { get; set; }
    }
}
