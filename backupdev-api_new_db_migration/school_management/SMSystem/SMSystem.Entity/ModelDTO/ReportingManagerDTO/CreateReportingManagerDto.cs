using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ReportingManagerDTO
{
    public sealed record class CreateReportingManagerDto
    (
        [Required] Guid EmployeeId,
        [Required] Guid ManagerId,
        [Required] ManagerType ManagerType,
        [Required] Guid AdminId
    );
}