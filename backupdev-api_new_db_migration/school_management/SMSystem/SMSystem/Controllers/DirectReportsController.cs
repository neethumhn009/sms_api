using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.ModelDTO.DirectReportDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DirectReportsController : ControllerBase
    {
        private readonly IDirectReportService _service;
        private readonly ApplicationDbContext _context;

        public DirectReportsController(IDirectReportService service, ApplicationDbContext context)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // [HttpGet]
        // public async Task<IActionResult> GetAll()
        // {
        //     var result = await _service.GetAllAsync();

        //     if (!result.Success)
        //     {
        //         return result.StatusCode switch
        //         {
        //             "400" => BadRequest(result),
        //             "404" => NotFound(result),
        //             "500" => StatusCode(500, result),
        //             _ => StatusCode(500, result)
        //         };
        //     }

        //     return Ok(result);
        // }

        [HttpGet("admin/{adminId}")]
        public async Task<IActionResult> GetByAdmin([FromRoute] Guid adminId)
        {
            var result = await _service.GetByAdminAsync(adminId);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser([FromRoute] Guid userId)
        {
            var result = await _service.GetByUserAsync(userId);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DirectReportCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _service.CreateAsync(dto);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] DirectReportUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _service.UpdateAsync(id, dto);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpPost("admin-impersonate-assign")]
        public async Task<IActionResult> AdminImpersonateAndAssignDirectReports([FromBody] AdminImpersonateDirectReportDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validate admin exists
                var adminUser = await _context.Users.FindAsync(dto.AdminId.ToString());
                if (adminUser == null)
                {
                    return BadRequest(new { message = "Invalid Admin ID" });
                }

                // Validate impersonated user exists
                var impersonatedUser = await _context.Users.FindAsync(dto.ImpersonatedManagerId.ToString());
                if (impersonatedUser == null)
                {
                    return BadRequest(new { message = "Invalid user to impersonate" });
                }

                // Get all employee details upfront to use in error messages
                var employeeIdStrings = dto.EmployeeIds.Select(id => id.ToString()).ToList();
                var allEmployees = await _context.Users
                    .Where(u => employeeIdStrings.Contains(u.Id))
                    .ToListAsync();

                var existingEmployeeIds = allEmployees.Select(u => Guid.Parse(u.Id)).ToList();
                var missingEmployees = dto.EmployeeIds.Except(existingEmployeeIds).ToList();
                if (missingEmployees.Any())
                {
                    return BadRequest(new { message = $"Invalid employee IDs: {string.Join(", ", missingEmployees)}" });
                }

                // Helper method to get full name
                string GetFullName(string? firstName, string? middleName, string? lastName)
                {
                    return string.Join(" ", new[] { firstName, middleName, lastName }
                        .Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                }

                var createdRecords = new List<object>();
                var errors = new List<string>();

                foreach (var employeeId in dto.EmployeeIds.Distinct())
                {
                    // Get employee details for this iteration
                    var employee = allEmployees.FirstOrDefault(e => e.Id == employeeId.ToString());
                    var employeeName = employee != null ? GetFullName(employee.FirstName, employee.MiddleName, employee.LastName) : $"Unknown Employee ({employeeId})";
                    var impersonatedManagerName = GetFullName(impersonatedUser.FirstName, impersonatedUser.MiddleName, impersonatedUser.LastName);

                    // Skip self-assignment
                    if (employeeId == dto.ImpersonatedManagerId)
                    {
                        errors.Add($"Cannot assign {employeeName} to themselves");
                        continue;
                    }

                    // CRITICAL VALIDATION: Check if employee is already a manager of the ImpersonatedManagerId
                    var isEmployeeManagerOfImpersonated = await _context.ReportingManagers
                        .AsNoTracking()
                        .AnyAsync(rm => rm.EmployeeId == dto.ImpersonatedManagerId && rm.ManagerId == employeeId);

                    if (isEmployeeManagerOfImpersonated)
                    {
                        errors.Add($"{employeeName} is already a manager of {impersonatedManagerName}. Cannot create reverse reporting relationship.");
                        continue;
                    }

                    // Check if employee already has a primary manager (if assigning primary)
                    if (dto.ManagerType == ManagerType.Primary)
                    {
                        var existingPrimary = await _context.ReportingManagers
                            .AnyAsync(r => r.EmployeeId == employeeId && r.ManagerType == ManagerType.Primary);
                        
                        if (existingPrimary)
                        {
                            errors.Add($"{employeeName} already has a primary manager");
                            continue;
                        }
                    }

                    // Check for duplicate assignment in ReportingManager
                    var existingReportingAssignment = await _context.ReportingManagers
                        .AnyAsync(r => r.EmployeeId == employeeId && 
                                      r.ManagerId == dto.ImpersonatedManagerId && 
                                      r.ManagerType == dto.ManagerType);

                    if (existingReportingAssignment)
                    {
                        errors.Add($"{employeeName} already reports to {impersonatedManagerName} as {dto.ManagerType}");
                        continue;
                    }

                    // Check for duplicate in DirectReports
                    var existingDirectReport = await _context.DirectReports
                        .AnyAsync(dr => dr.UserId == employeeId);

                    // 1. Create/Update DirectReport entry
                    DirectReports directReport;
                    if (existingDirectReport)
                    {
                        directReport = await _context.DirectReports
                            .FirstAsync(dr => dr.UserId == employeeId);
                        
                        // Update existing record
                        directReport.AdminId = dto.AdminId;
                        if (dto.DepartmentId.HasValue) directReport.DepartmentId = dto.DepartmentId;
                        if (dto.DesignationId.HasValue) directReport.DesignationId = dto.DesignationId;
                        
                        _context.DirectReports.Update(directReport);
                    }
                    else
                    {
                        // Create new DirectReport
                        directReport = new DirectReports
                        {
                            UserId = employeeId,
                            AdminId = dto.AdminId,
                            DepartmentId = dto.DepartmentId,
                            DesignationId = dto.DesignationId
                        };
                        _context.DirectReports.Add(directReport);
                    }

                    // 2. Create corresponding ReportingManager entry (THIS IS THE KEY LINKING)
                    var reportingManager = new ReportingManager
                    {
                        EmployeeId = employeeId,
                        ManagerId = dto.ImpersonatedManagerId,  // ✅ Impersonated employee becomes manager
                        ManagerType = dto.ManagerType,
                        AdminId = dto.AdminId
                    };
                    _context.ReportingManagers.Add(reportingManager);

                    createdRecords.Add(new
                    {
                        EmployeeId = employeeId,
                        EmployeeName = employeeName,
                        ManagerId = dto.ImpersonatedManagerId,
                        ManagerName = impersonatedManagerName,
                        ManagerType = dto.ManagerType.ToString(),
                        DirectReportCreated = !existingDirectReport,
                        DirectReportUpdated = existingDirectReport,
                        ReportingManagerCreated = true
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Admin impersonation assignment completed successfully",
                    impersonatedBy = new
                    {
                        adminId = dto.AdminId,
                        adminName = GetFullName(adminUser.FirstName, adminUser.MiddleName, adminUser.LastName)
                    },
                    impersonatedManager = new
                    {
                        managerId = dto.ImpersonatedManagerId,
                        managerName = GetFullName(impersonatedUser.FirstName, impersonatedUser.MiddleName, impersonatedUser.LastName),
                        managerEmail = impersonatedUser.Email
                    },
                    createdRecords,
                    errors = errors.Any() ? errors : null,
                    totalProcessed = createdRecords.Count,
                    totalErrors = errors.Count
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("manager/{managerId}")]
        public async Task<IActionResult> GetByManager([FromRoute] Guid managerId)
        {
            var result = await _service.GetByManagerAsync(managerId);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "400" => BadRequest(result),
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }
    }
}