using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.caretakerdto
{
    public class Caretakerresponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
      
        public UserStatus Status { get; set; }
        public AssignedDetailsResponse? AssignedDetails { get; set; } // Nullable to avoid issues
    }

    public class AssignedDetailsResponse
    {
        public int BusId { get; set; }
        public string CaretakerName { get; set; }
        public string DriverName { get; set; }
    }

    }

