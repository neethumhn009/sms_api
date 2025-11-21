using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ReportingManagerDTO
{
    public sealed record class ReportingManagerDto
    (
        int Id,
        Guid EmployeeId,
        Guid ManagerId,
        ManagerType ManagerType,
        Guid AdminId,

          // Manager name parts
        string? ManagerFirstName,
        string? ManagerMiddleName,
        string? ManagerLastName,

        // (Optional) Employee name parts, if you need them too
        string? EmployeeFirstName,
        string? EmployeeMiddleName,
        string? EmployeeLastName
    );

}