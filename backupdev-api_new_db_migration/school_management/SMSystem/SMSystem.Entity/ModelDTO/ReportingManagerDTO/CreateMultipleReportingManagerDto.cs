using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ReportingManagerDTO
{
    public sealed record class CreateMultipleReportingManagerDto
    (
        [Required] List<Guid> EmployeeIds, // Multiple employees
        [Required] Guid ManagerId,
        [Required] ManagerType ManagerType,
        [Required] Guid AdminId
    );
}