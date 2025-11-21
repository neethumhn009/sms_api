using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ReportingManagerDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportingManagerController : ControllerBase
    {
        private readonly IReportingManagerRepository _repository;
        private readonly ApplicationDbContext _context;

        public ReportingManagerController(IReportingManagerRepository repository, ApplicationDbContext context)
        {
            _repository = repository;
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // Helper to build full name with optional middle name (skips null/empty parts and fixes spacing)
        private static string FullName(string? first, string? middle, string? last) =>
            string.Join(" ", new[] { first, middle, last }.Where(s => !string.IsNullOrWhiteSpace(s)));

        [HttpPost]
        public async Task<IActionResult> Create(CreateReportingManagerDto dto, CancellationToken ct)
        {
            try
            {
                var reportingManager = new ReportingManager
                {
                    EmployeeId = dto.EmployeeId,
                    ManagerId = dto.ManagerId,
                    ManagerType = dto.ManagerType,
                    AdminId = dto.AdminId
                };

                var result = await _repository.AddAsync(reportingManager, ct);

                // Get manager details for response
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == dto.ManagerId.ToString(), ct);

                return Ok(new
                {
                    result.Id,
                    result.EmployeeId,
                    result.ManagerId,
                    ManagerName = manager != null
                        ? FullName(manager.FirstName, manager.MiddleName, manager.LastName)
                        : "Unknown Manager",
                    ManagerDepartment = manager?.Department?.DepartmentName ?? "No Department",
                    ManagerDesignation = manager?.Designation?.Name ?? "No Designation",
                    result.ManagerType,
                    result.AdminId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(Guid employeeId, CancellationToken ct)
        {
            try
            {
                // Get reporting relationships with manager details
                var reportingRelationships = await _context.ReportingManagers
                    .Where(r => r.EmployeeId == employeeId)
                    .ToListAsync(ct);

                if (!reportingRelationships.Any())
                {
                    return Ok(new
                    {
                        EmployeeId = employeeId,
                        Managers = new List<object>(),
                        Message = "No reporting manager assigned"
                    });
                }

                // Get manager details
                var managerIds = reportingRelationships.Select(r => r.ManagerId.ToString()).ToList();
                var managers = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .Where(u => managerIds.Contains(u.Id))
                    .ToListAsync(ct);

                var managersWithDetails = reportingRelationships.Select(r =>
                {
                    var manager = managers.FirstOrDefault(m => m.Id == r.ManagerId.ToString());
                    return new
                    {
                        r.Id,
                        r.EmployeeId,
                        r.ManagerId,
                        ManagerName = manager != null
                            ? FullName(manager.FirstName, manager.MiddleName, manager.LastName)
                            : "Unknown Manager",
                        ManagerDepartment = manager?.Department?.DepartmentName ?? "No Department",
                        ManagerDesignation = manager?.Designation?.Name ?? "No Designation",
                        r.ManagerType,
                        r.AdminId
                    };
                }).ToList();

                return Ok(new
                {
                    Success = true,
                    StatusCode = "200",
                    Data = managersWithDetails
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("manager/{managerId}")]
        public async Task<IActionResult> GetByManager(Guid managerId, CancellationToken ct)
        {
            try
            {
                // Get manager details first
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == managerId.ToString(), ct);

                if (manager == null)
                {
                    return NotFound(new { message = "Manager not found" });
                }

                var list = await _repository.GetByManagerIdAsync(managerId, ct);
                if (!list.Any())
                {
                    return Ok(new
                    {
                        ManagerId = managerId,
                        ManagerName = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        ManagerDepartment = manager.Department?.DepartmentName ?? "No Department",
                        ManagerDesignation = manager.Designation?.Name ?? "No Designation",
                        DirectReports = new List<object>()
                    });
                }

                return Ok(new
                {
                    ManagerId = managerId,
                    ManagerName = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                    ManagerDepartment = manager.Department?.DepartmentName ?? "No Department",
                    ManagerDesignation = manager.Designation?.Name ?? "No Designation",
                    DirectReports = list.Select(r => new
                    {
                        r.Id,
                        r.EmployeeId,
                        r.ManagerId,
                        r.ManagerType,
                        r.AdminId
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("manager/{managerId}/directreports")]
        public async Task<IActionResult> GetDirectReports(Guid managerId, CancellationToken ct)
        {
            try
            {
                // Get manager details
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == managerId.ToString(), ct);

                if (manager == null)
                {
                    return NotFound(new { message = "Manager not found" });
                }

                var reports = await _repository.GetDirectReportsAsync(managerId, ct);

                return Ok(new
                {
                    Manager = new
                    {
                        Id = managerId,
                        Name = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        Department = manager.Department?.DepartmentName ?? "No Department",
                        Designation = manager.Designation?.Name ?? "No Designation"
                    },
                    DirectReports = reports.Select(r => new
                    {
                        r.EmployeeId,
                        r.ManagerType
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> CreateMultiple(CreateMultipleReportingManagerDto dto, CancellationToken ct)
        {
            if (dto.EmployeeIds == null || !dto.EmployeeIds.Any())
                return BadRequest("EmployeeIds cannot be empty.");

            try
            {
                // Get manager details
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == dto.ManagerId.ToString(), ct);

                if (manager == null)
                {
                    return BadRequest(new { message = "Invalid Manager ID" });
                }

                var createdAssignments = new List<object>();

                foreach (var empId in dto.EmployeeIds.Distinct())
                {
                    if (empId == dto.ManagerId) continue; // Skip self-assignment

                    var existing = await _repository.GetByEmployeeIdAsync(empId, ct);

                    // Skip employees who already have a primary manager if type is Primary
                    if (dto.ManagerType == ManagerType.Primary && existing.Data.Any(r => r.ManagerType == ManagerType.Primary))
                        continue;

                    // Skip duplicate assignments
                    if (existing.Data.Any(r => r.ManagerId == dto.ManagerId && r.ManagerType == dto.ManagerType))
                        continue;

                    var reportingManager = new ReportingManager
                    {
                        EmployeeId = empId,
                        ManagerId = dto.ManagerId,
                        ManagerType = dto.ManagerType,
                        AdminId = dto.AdminId
                    };

                    var result = await _repository.AddAsync(reportingManager, ct);

                    createdAssignments.Add(new
                    {
                        result.Id,
                        result.EmployeeId,
                        result.ManagerId,
                        ManagerName = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        ManagerDepartment = manager.Department?.DepartmentName ?? "No Department",
                        ManagerDesignation = manager.Designation?.Name ?? "No Designation",
                        result.ManagerType,
                        result.AdminId
                    });
                }

                return Ok(new
                {
                    Manager = new
                    {
                        Id = dto.ManagerId,
                        Name = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        Department = manager.Department?.DepartmentName ?? "No Department",
                        Designation = manager.Designation?.Name ?? "No Designation"
                    },
                    CreatedAssignments = createdAssignments,
                    TotalCreated = createdAssignments.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReportingManagerDto dto, CancellationToken ct)
        {
            try
            {
                var updated = await _repository.UpdateByEmployeeIdAsync(id, dto.ManagerId, dto.ManagerType, dto.AdminId, ct);
                if (updated == null) return NotFound();

                // Get manager details for response
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == dto.ManagerId.ToString(), ct);

                return Ok(new
                {
                    updated.Id,
                    updated.EmployeeId,
                    updated.ManagerId,
                    ManagerName = manager != null
                        ? FullName(manager.FirstName, manager.MiddleName, manager.LastName)
                        : "Unknown Manager",
                    ManagerDepartment = manager?.Department?.DepartmentName ?? "No Department",
                    ManagerDesignation = manager?.Designation?.Name ?? "No Designation",
                    updated.ManagerType,
                    updated.AdminId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _repository.DeleteAsync(id, ct);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    "404" => NotFound(result),
                    "500" => StatusCode(500, result),
                    _ => StatusCode(500, result)
                };
            }

            return Ok(result);
        }

        [HttpPost("admin-direct-assign")]
        public async Task<IActionResult> AdminDirectAssignReportingManager([FromBody] AdminDirectAssignReportingManagerDto dto, CancellationToken ct)
        {
            try
            {
                // Validate admin exists
                var adminUser = await _context.Users.FindAsync(dto.AdminId.ToString());
                if (adminUser == null)
                {
                    return BadRequest(new { message = "Invalid Admin ID" });
                }

                // Validate manager exists and get details
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == dto.ManagerId.ToString(), ct);

                if (manager == null)
                {
                    return BadRequest(new { message = "Invalid Manager ID" });
                }

                var createdAssignments = new List<object>();
                var errors = new List<string>();

                foreach (var employeeId in dto.EmployeeIds.Distinct())
                {
                    // Validate employee exists
                    var employee = await _context.Users.FindAsync(employeeId.ToString());
                    if (employee == null)
                    {
                        errors.Add($"Employee {employeeId} not found");
                        continue;
                    }

                    // Skip self-assignment
                    if (employeeId == dto.ManagerId)
                    {
                        errors.Add($"Cannot assign manager {dto.ManagerId} to themselves");
                        continue;
                    }

                    // Check if employee already has a primary manager (if assigning primary)
                    if (dto.ManagerType == ManagerType.Primary)
                    {
                        var existingPrimary = await _context.ReportingManagers
                            .AnyAsync(r => r.EmployeeId == employeeId && r.ManagerType == ManagerType.Primary, ct);

                        if (existingPrimary)
                        {
                            errors.Add($"Employee {employeeId} already has a primary manager");
                            continue;
                        }
                    }

                    // Check for duplicate assignment
                    var existingAssignment = await _context.ReportingManagers
                        .AnyAsync(r => r.EmployeeId == employeeId &&
                                       r.ManagerId == dto.ManagerId &&
                                       r.ManagerType == dto.ManagerType, ct);

                    if (existingAssignment)
                    {
                        errors.Add($"Employee {employeeId} already reports to {dto.ManagerId} as {dto.ManagerType}");
                        continue;
                    }

                    // Create the reporting relationship
                    var reportingManager = new ReportingManager
                    {
                        EmployeeId = employeeId,
                        ManagerId = dto.ManagerId,
                        ManagerType = dto.ManagerType,
                        AdminId = dto.AdminId
                    };

                    var result = await _repository.AddAsync(reportingManager, ct);

                    createdAssignments.Add(new
                    {
                        result.Id,
                        result.EmployeeId,
                        EmployeeName = FullName(employee.FirstName, employee.MiddleName, employee.LastName),
                        result.ManagerId,
                        ManagerName = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        ManagerDepartment = manager.Department?.DepartmentName ?? "No Department",
                        ManagerDesignation = manager.Designation?.Name ?? "No Designation",
                        result.ManagerType,
                        result.AdminId,
                        CreatedByAdmin = FullName(adminUser.FirstName, adminUser.MiddleName, adminUser.LastName)
                    });
                }

                return Ok(new
                {
                    message = "Direct reporting manager assignment completed",
                    assignedBy = new
                    {
                        adminId = dto.AdminId,
                        adminName = FullName(adminUser.FirstName, adminUser.MiddleName, adminUser.LastName)
                    },
                    manager = new
                    {
                        managerId = dto.ManagerId,
                        managerName = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        managerDepartment = manager.Department?.DepartmentName ?? "No Department",
                        managerDesignation = manager.Designation?.Name ?? "No Designation"
                    },
                    createdAssignments,
                    errors = errors.Any() ? errors : null,
                    totalProcessed = createdAssignments.Count,
                    totalErrors = errors.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("employee/{employeeId}/details")]
        public async Task<IActionResult> GetEmployeeReportingDetails(Guid employeeId, CancellationToken ct)
        {
            try
            {
                // Get employee details
                var employee = await _context.Users.FindAsync(employeeId.ToString());
                if (employee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                // Get reporting relationships
                var reportingRelationships = await _context.ReportingManagers
                    .Where(r => r.EmployeeId == employeeId)
                    .ToListAsync(ct);

                if (!reportingRelationships.Any())
                {
                    return Ok(new
                    {
                        employee = new
                        {
                            id = employeeId,
                            name = FullName(employee.FirstName, employee.MiddleName, employee.LastName),
                            email = employee.Email
                        },
                        managers = new List<object>(),
                        message = "No reporting manager assigned"
                    });
                }

                // Get manager details with department and designation
                var managerIds = reportingRelationships.Select(r => r.ManagerId.ToString()).ToList();
                var managers = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .Where(u => managerIds.Contains(u.Id))
                    .ToListAsync(ct);

                // Get admin details who created the relationships
                var adminIds = reportingRelationships.Select(r => r.AdminId.ToString()).ToList();
                var admins = await _context.Users
                    .Where(u => adminIds.Contains(u.Id))
                    .ToListAsync(ct);

                var managerDetails = reportingRelationships.Select(r =>
                {
                    var manager = managers.FirstOrDefault(m => m.Id == r.ManagerId.ToString());
                    var admin = admins.FirstOrDefault(a => a.Id == r.AdminId.ToString());

                    return new
                    {
                        relationshipId = r.Id,
                        managerId = r.ManagerId,
                        managerName = manager != null
                            ? FullName(manager.FirstName, manager.MiddleName, manager.LastName)
                            : "Unknown Manager",
                        managerEmail = manager?.Email,
                        managerDepartment = manager?.Department?.DepartmentName ?? "No Department",
                        managerDesignation = manager?.Designation?.Name ?? "No Designation",
                        managerType = r.ManagerType.ToString(),
                        assignedByAdmin = admin != null
                            ? FullName(admin.FirstName, admin.MiddleName, admin.LastName)
                            : "Unknown Admin",
                        assignedByAdminId = r.AdminId
                    };
                }).ToList();

                return Ok(new
                {
                    employee = new
                    {
                        id = employeeId,
                        name = FullName(employee.FirstName, employee.MiddleName, employee.LastName),
                        email = employee.Email
                    },
                    managers = managerDetails
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("available-employees/{managerId}")]
        public async Task<IActionResult> GetAvailableEmployeesForManager(Guid managerId, [FromQuery] ManagerType managerType, CancellationToken ct)
        {
            try
            {
                // Get manager details
                var manager = await _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                    .FirstOrDefaultAsync(u => u.Id == managerId.ToString(), ct);

                if (manager == null)
                {
                    return NotFound(new { message = "Manager not found" });
                }

                // Get all users except the manager themselves
                var allUsers = await _context.Users
                    .Where(u => u.Id != managerId.ToString())
                    .ToListAsync(ct);

                if (managerType == ManagerType.Primary)
                {
                    // For primary manager, exclude employees who already have a primary manager
                    var employeesWithPrimaryManager = await _context.ReportingManagers
                        .Where(r => r.ManagerType == ManagerType.Primary)
                        .Select(r => r.EmployeeId.ToString())
                        .ToListAsync(ct);

                    allUsers = allUsers.Where(u => !employeesWithPrimaryManager.Contains(u.Id)).ToList();
                }

                // Exclude employees already assigned to this manager with the same type
                var alreadyAssigned = await _context.ReportingManagers
                    .Where(r => r.ManagerId == managerId && r.ManagerType == managerType)
                    .Select(r => r.EmployeeId.ToString())
                    .ToListAsync(ct);

                var availableEmployees = allUsers
                    .Where(u => !alreadyAssigned.Contains(u.Id))
                    .Select(u => new
                    {
                        id = Guid.Parse(u.Id),
                        name = FullName(u.FirstName, u.MiddleName, u.LastName),
                        email = u.Email
                    })
                    .OrderBy(u => u.name)
                    .ToList();

                return Ok(new
                {
                    manager = new
                    {
                        id = managerId,
                        name = FullName(manager.FirstName, manager.MiddleName, manager.LastName),
                        department = manager.Department?.DepartmentName ?? "No Department",
                        designation = manager.Designation?.Name ?? "No Designation"
                    },
                    managerType = managerType.ToString(),
                    availableEmployees,
                    totalAvailable = availableEmployees.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}
