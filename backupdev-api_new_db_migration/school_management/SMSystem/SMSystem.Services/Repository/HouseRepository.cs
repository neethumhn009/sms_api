using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.HouseDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class HouseRepository : IHouseRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HouseRepository> _logger;

        public HouseRepository(ApplicationDbContext context, ILogger<HouseRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResult<AssignHouseResponse>> AssigntoStudentAsync(AssignHouseRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Assigning HouseId: {HouseId} to StudentId: {StudentId}", request.HouseId, request.StudentId);

            // Validate student exists
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == request.StudentId && !s.IsDeleted, cancellationToken);
            if (student == null)
            {
                _logger.LogWarning("Student not found with Id: {StudentId}", request.StudentId);
                return new ApiResult<AssignHouseResponse>
                {
                    Success = false,
                    Message = "Student not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid StudentId provided." }
                };
            }

            // Validate house exists
            var house = await _context.Houses.FirstOrDefaultAsync(h => h.Id == request.HouseId && !h.IsDeleted, cancellationToken);
            if (house == null)
            {
                _logger.LogWarning("House not found with Id: {HouseId}", request.HouseId);
                return new ApiResult<AssignHouseResponse>
                {
                    Success = false,
                    Message = "House not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid HouseId provided." }
                };
            }

            // Check if student is already assigned to ANY house (including deleted ones for update scenario)
            var existingAssignment = await _context.StudentHouseAssignments
                .FirstOrDefaultAsync(sha => sha.StudentId == request.StudentId, cancellationToken);

            StudentHouseAssignment assignment;
            string statusCode;
            string message;

            if (existingAssignment != null)
            {
                // Update existing assignment (handles both active and soft-deleted records)
                _logger.LogInformation("Updating existing assignment for Student {StudentId} from HouseId: {OldHouseId} to HouseId: {NewHouseId}", 
                    request.StudentId, existingAssignment.HouseId, request.HouseId);

                existingAssignment.HouseId = request.HouseId;
                existingAssignment.AssignedDate = DateTime.UtcNow;
                existingAssignment.IsDeleted = false; // Reactivate if it was soft-deleted

                _context.StudentHouseAssignments.Update(existingAssignment);
                
                try
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Student {StudentId} house assignment updated successfully to HouseId: {HouseId}", 
                        request.StudentId, request.HouseId);
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database error while updating house assignment for Student {StudentId} to HouseId: {HouseId}", 
                        request.StudentId, request.HouseId);
                    return new ApiResult<AssignHouseResponse>
                    {
                        Success = false,
                        Message = "Failed to update house assignment due to database constraint.",
                        Data = null,
                        StatusCode = "500",
                        Errors = new List<string> { "Database constraint violation. Please contact administrator." }
                    };
                }

                assignment = existingAssignment;
                statusCode = "200";
                message = "Student house assignment updated successfully.";
            }
            else
            {
                // Create new assignment
                _logger.LogInformation("Creating new house assignment for Student {StudentId}", request.StudentId);

                var newAssignment = new StudentHouseAssignment
                {
                    StudentId = request.StudentId,
                    HouseId = request.HouseId,
                    AssignedDate = DateTime.UtcNow,
                    IsDeleted = false
                };

                await _context.StudentHouseAssignments.AddAsync(newAssignment, cancellationToken);
                
                try
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Student {StudentId} successfully assigned to House {HouseId} with AssignmentId: {AssignmentId}", 
                        request.StudentId, request.HouseId, newAssignment.Id);
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database error while assigning Student {StudentId} to HouseId: {HouseId}", 
                        request.StudentId, request.HouseId);
                    return new ApiResult<AssignHouseResponse>
                    {
                        Success = false,
                        Message = "Failed to assign student to house due to database constraint.",
                        Data = null,
                        StatusCode = "500",
                        Errors = new List<string> { "Database constraint violation. Another student may already be assigned to this house." }
                    };
                }

                assignment = newAssignment;
                statusCode = "201";
                message = "Student assigned to house successfully.";
            }

            return new ApiResult<AssignHouseResponse>
            {
                Success = true,
                Message = message,
                Data = new AssignHouseResponse
                {
                    AssignId = assignment.Id,
                    StudentId = assignment.StudentId,
                    HouseId = assignment.HouseId
                },
                StatusCode = statusCode,
                Errors = new List<string> { }
            };
        }

        public async Task<ApiResult<GetHouseResponse>> CreateHouseAsync(CreateHouseRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating house with name: {HouseName} for SchoolId: {SchoolId}", request.HouseName, request.SchoolId);

            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == request.SchoolId);
            if (school == null)
            {
                _logger.LogWarning("School not found with Id: {SchoolId}", request.SchoolId);
                return new ApiResult<GetHouseResponse>
                {
                    Success = false,
                    Message = "School not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid SchoolId provided." }
                };
            }

            var newHouse = new House
            {
                HouseName = request.HouseName.Trim(),
                HouseColor = request.HouseColor.Trim(),
                SchoolId = request.SchoolId
                //TODO implement validation for created by user feature after Jwt
            };

            await _context.Houses.AddAsync(newHouse, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("House created successfully with Id: {HouseId}, Name: {HouseName}", newHouse.Id, newHouse.HouseName);

            return new ApiResult<GetHouseResponse>
            {
                Success = true,
                Message = "House created successfully.",
                Data = new GetHouseResponse
                {
                    Id = newHouse.Id,
                    HouseName = newHouse.HouseName,
                    HouseColor = newHouse.HouseColor
                },
                StatusCode = "201",
                Errors = new List<string> { }
            };
        }

        public async Task<ApiResult<string>> DeleteHouseAsync(int Id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Attempting to delete house with Id: {HouseId}", Id);

            var house = await _context.Houses.FirstOrDefaultAsync(s => s.Id == Id);
            if (house == null)
            {
                _logger.LogWarning("House not found with Id: {HouseId}", Id);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "House not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid HouseId provided." }
                };
            }

            house.IsDeleted = true;
            _context.Houses.Update(house);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("House deleted successfully with Id: {HouseId}, Name: {HouseName}", Id, house.HouseName);

            return new ApiResult<string>
            {
                Success = true,
                Message = "House deleted successfully.",
                Data = null,
                StatusCode = "200",
                Errors = new List<string> { }
            };

        }

        public async Task<ApiResult<List<GetHouseResponse>>> GetAllHouseAsync(int schoolId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving all houses for SchoolId: {SchoolId}", schoolId);

            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == schoolId);
            if (school == null)
            {
                _logger.LogWarning("School not found with Id: {SchoolId}", schoolId);
                return new ApiResult<List<GetHouseResponse>>
                {
                    Success = false,
                    Message = "School not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid SchoolId provided." }
                };
            }

            var houses = await _context.Houses.Where(h => h.SchoolId == schoolId && !h.IsDeleted).ToListAsync(cancellationToken);

            var houseResponses = houses.Select(h => new GetHouseResponse
            {
                Id = h.Id,
                HouseName = h.HouseName,
                HouseColor = h.HouseColor
            }).ToList();

            _logger.LogInformation("Retrieved {HouseCount} houses for SchoolId: {SchoolId}", houseResponses.Count, schoolId);

            return new ApiResult<List<GetHouseResponse>>
            {
                Success = true,
                Message = "Houses retrieved successfully.",
                Data = houseResponses,
                StatusCode = "200",
                Errors = new List<string> { }
            };
        }

        public async Task<ApiResult<GetHouseResponse>> GetHouseByIdAsync(int houseId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving house with Id: {HouseId}", houseId);

            var house = await _context.Houses.Where(h => h.Id == houseId && !h.IsDeleted)
            .Select(
                h => new GetHouseResponse
                {
                    Id = h.Id,
                    HouseName = h.HouseName,
                    HouseColor = h.HouseColor
                }
            )
            .FirstOrDefaultAsync(cancellationToken);

            if (house == null)
            {
                _logger.LogWarning("House not found with Id: {HouseId}", houseId);
                return new ApiResult<GetHouseResponse>
                {
                    Success = false,
                    Message = "House not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid HouseId provided." }
                };
            }

            _logger.LogInformation("House retrieved successfully with Id: {HouseId}, Name: {HouseName}", house.Id, house.HouseName);

            return new ApiResult<GetHouseResponse>
            {
                Success = true,
                Message = "Houses retrieved successfully.",
                Data = house,
                StatusCode = "200",
                Errors = new List<string> { }
            };
        }

        public  async Task<ApiResult<GetHouseResponse>> UpdateHouseAsync(UpdateHouseRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Updating house with Id: {HouseId}", request.houseId);

            var house = await _context.Houses.Where(h => h.Id == request.houseId && !h.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

            if (house == null)
            {
                _logger.LogWarning("House not found with Id: {HouseId}", request.houseId);
                return new ApiResult<GetHouseResponse>
                {
                    Success = false,
                    Message = "House not found.",
                    Data = null,
                    StatusCode = "404",
                    Errors = new List<string> { "Invalid HouseId provided." }
                };
            }

            house.HouseName = request.HouseName.Trim();
            house.HouseColor = request.HouseColor.Trim();

            _context.Houses.Update(house);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("House updated successfully with Id: {HouseId}, Name: {HouseName}", house.Id, house.HouseName);

            return new ApiResult<GetHouseResponse>
            {
                Success = true,
                Message = "House updated successfully.",
                Data = new GetHouseResponse
                {
                    Id = house.Id,
                    HouseName = house.HouseName,
                    HouseColor = house.HouseColor
                },
                StatusCode = "200",
                Errors = new List<string> {  }
            };

        }
    }
}