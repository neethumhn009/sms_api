using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ReportingManagerDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ReportingManagerRepository : IReportingManagerRepository
    {
        private readonly ApplicationDbContext _db;
        public ReportingManagerRepository(ApplicationDbContext db) => _db = db;
        
        public async Task<ReportingManager> AddAsync(ReportingManager reportingManager, CancellationToken cancellationToken = default)
        {
            // Validate that both employee and manager are active users
            var employeeExists = await _db.Users
                .AnyAsync(u => u.Id == reportingManager.EmployeeId.ToString() && u.Status == UserStatus.Active, cancellationToken);
            
            if (!employeeExists)
                throw new InvalidOperationException("Employee user is not active or does not exist.");

            var managerExists = await _db.Users
                .AnyAsync(u => u.Id == reportingManager.ManagerId.ToString() && u.Status == UserStatus.Active, cancellationToken);
            
            if (!managerExists)
                throw new InvalidOperationException("Manager user is not active or does not exist.");

            // Check for duplicate assignment: same manager assigned to same employee
            var existingAssignment = await _db.ReportingManagers
                .AnyAsync(r => r.EmployeeId == reportingManager.EmployeeId &&
                               r.ManagerId == reportingManager.ManagerId,
                          cancellationToken);
            
            if (existingAssignment)
                throw new InvalidOperationException("This manager is already assigned to this employee.");

            // Optional: enforce only 1 Primary manager per employee
            if (reportingManager.ManagerType == ManagerType.Primary)
            {
                var existingPrimary = await _db.ReportingManagers
                    .AnyAsync(r => r.EmployeeId == reportingManager.EmployeeId &&
                                   r.ManagerType == ManagerType.Primary,
                              cancellationToken);
                if (existingPrimary)
                    throw new InvalidOperationException("Employee already has a Primary manager assigned.");
            }

            _db.ReportingManagers.Add(reportingManager);
            await _db.SaveChangesAsync(cancellationToken);
            return reportingManager;
        }

        public async Task<ApiResult<IEnumerable<ReportingManagerDto>>> GetByEmployeeIdAsync(
     Guid employeeId, CancellationToken cancellationToken = default)
        {
            var employeeExists = await _db.Users
                .AnyAsync(u => u.Id == employeeId.ToString() && u.Status == UserStatus.Active, cancellationToken);

            if (!employeeExists)
            {
                return new ApiResult<IEnumerable<ReportingManagerDto>>
                {
                    Success = false,
                    Data = Array.Empty<ReportingManagerDto>(),
                    Message = "Employee is not active or does not exist",
                    StatusCode = "404"
                };
            }

            var data = await (
                from r in _db.ReportingManagers
                join m in _db.Users on r.ManagerId.ToString() equals m.Id
                join e in _db.Users on r.EmployeeId.ToString() equals e.Id
                where r.EmployeeId == employeeId
                      && m.Status == UserStatus.Active
                      && e.Status == UserStatus.Active
                select new ReportingManagerDto(
                    r.Id, r.EmployeeId, r.ManagerId, r.ManagerType, r.AdminId,
                    m.FirstName, m.MiddleName, m.LastName,
                    e.FirstName, e.MiddleName, e.LastName
                )
            ).ToListAsync(cancellationToken);

            return new ApiResult<IEnumerable<ReportingManagerDto>>
            {
                Success = true,
                Data = data,
                Message = "Active reporting managers fetched successfully",
                StatusCode = "200"
            };
        }

        public async Task<IEnumerable<ReportingManager>> GetDirectReportsAsync(Guid managerId, CancellationToken ct = default)
        {
            // First check if the manager is active
            var managerExists = await _db.Users
                .AnyAsync(u => u.Id == managerId.ToString() && u.Status == UserStatus.Active, ct);

            if (!managerExists)
                return new List<ReportingManager>();

            // Get direct reports where both manager and employee are active
            return await _db.ReportingManagers
                .Where(r => r.ManagerId == managerId)
                .Where(r => _db.Users.Any(u => u.Id == r.EmployeeId.ToString() && u.Status == UserStatus.Active))
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<ReportingManager>> AddBulkAsync(IEnumerable<ReportingManager> entities, CancellationToken ct = default)
        {
            if (entities == null || !entities.Any()) return new List<ReportingManager>();

            // Validate that all employees and managers in the bulk operation are active
            var allEmployeeIds = entities.Select(e => e.EmployeeId.ToString()).Distinct().ToList();
            var allManagerIds = entities.Select(e => e.ManagerId.ToString()).Distinct().ToList();
            var allUserIds = allEmployeeIds.Concat(allManagerIds).Distinct().ToList();

            var activeUsers = await _db.Users
                .Where(u => allUserIds.Contains(u.Id) && u.Status == UserStatus.Active)
                .Select(u => u.Id)
                .ToListAsync(ct);

            var inactiveEmployees = allEmployeeIds.Except(activeUsers).ToList();
            var inactiveManagers = allManagerIds.Except(activeUsers).ToList();

            if (inactiveEmployees.Any() || inactiveManagers.Any())
            {
                var errorMessage = "Cannot add reporting relationships for inactive users. ";
                if (inactiveEmployees.Any())
                    errorMessage += $"Inactive employees: {string.Join(", ", inactiveEmployees)}. ";
                if (inactiveManagers.Any())
                    errorMessage += $"Inactive managers: {string.Join(", ", inactiveManagers)}.";
                
                throw new InvalidOperationException(errorMessage);
            }

            await _db.ReportingManagers.AddRangeAsync(entities, ct);
            await _db.SaveChangesAsync(ct);
            return entities.ToList();
        }

        public async Task<IEnumerable<ReportingManager>> GetByManagerIdAsync(Guid managerId, CancellationToken cancellationToken = default)
        {
            // First check if the manager is active
            var managerExists = await _db.Users
                .AnyAsync(u => u.Id == managerId.ToString() && u.Status == UserStatus.Active, cancellationToken);

            if (!managerExists)
                return new List<ReportingManager>();

            // Get reporting relationships where both manager and employee are active
            return await _db.ReportingManagers
                .Where(r => r.ManagerId == managerId)
                .Where(r => _db.Users.Any(u => u.Id == r.EmployeeId.ToString() && u.Status == UserStatus.Active))
                .ToListAsync(cancellationToken);
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _db.ReportingManagers.FindAsync(new object[] { id }, cancellationToken);
                
                if (entity == null)
                {
                    return new ApiResult<bool>
                    {
                        Success = false,
                        Data = false,
                        Message = $"Reporting manager with ID {id} not found",
                        StatusCode = "404"
                    };
                }

                _db.ReportingManagers.Remove(entity);
                await _db.SaveChangesAsync(cancellationToken);
                
                return new ApiResult<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Reporting manager deleted successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<bool>
                {
                    Success = false,
                    Data = false,
                    Message = "Failed to delete reporting manager",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ReportingManager?> UpdateAsync(int id, Guid newManagerId, ManagerType newManagerType, Guid adminId, CancellationToken ct = default)
        {
            var entity = await _db.ReportingManagers.FindAsync(new object[] { id }, ct);
            if (entity == null) return null;

            // Validate that the new manager is active
            var newManagerExists = await _db.Users
                .AnyAsync(u => u.Id == newManagerId.ToString() && u.Status == UserStatus.Active, ct);

            if (!newManagerExists)
                throw new InvalidOperationException("New manager user is not active or does not exist.");

            // Validate that the employee is still active
            var employeeExists = await _db.Users
                .AnyAsync(u => u.Id == entity.EmployeeId.ToString() && u.Status == UserStatus.Active, ct);

            if (!employeeExists)
                throw new InvalidOperationException("Employee user is not active or does not exist.");

            entity.ManagerId = newManagerId;
            entity.ManagerType = newManagerType;
            entity.AdminId = adminId;

            _db.ReportingManagers.Update(entity);
            await _db.SaveChangesAsync(ct);

            return entity;
        }

        public async Task<ReportingManager?> UpdateByEmployeeIdAsync(
            Guid employeeId,
            Guid newManagerId,
            ManagerType newManagerType,
            Guid adminId,
            CancellationToken ct = default)
        {
            // Validate that the employee is active
            var employeeExists = await _db.Users
                .AnyAsync(u => u.Id == employeeId.ToString() && u.Status == UserStatus.Active, ct);

            if (!employeeExists)
                throw new InvalidOperationException("Employee user is not active or does not exist.");

            // Validate that the new manager is active
            var newManagerExists = await _db.Users
                .AnyAsync(u => u.Id == newManagerId.ToString() && u.Status == UserStatus.Active, ct);

            if (!newManagerExists)
                throw new InvalidOperationException("New manager user is not active or does not exist.");

            var entity = await _db.ReportingManagers
                .FirstOrDefaultAsync(r => r.EmployeeId == employeeId, ct);

            if (entity == null) return null;

            entity.ManagerId = newManagerId;
            entity.ManagerType = newManagerType;
            entity.AdminId = adminId;

            _db.ReportingManagers.Update(entity);
            await _db.SaveChangesAsync(ct);

            return entity;
        }
    }
}