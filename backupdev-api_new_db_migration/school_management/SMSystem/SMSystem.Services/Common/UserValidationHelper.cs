using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Security;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;

namespace SMSystem.Services.Common;

public static class UserValidationHelper
{
    public static ApiResult<string> ValidateUserRequest(CreateUserRequest request)
    {
        if (request == null)
        {
            return new ApiResult<string> { Success = false, Message = "User request cannot be null", StatusCode = "400" };
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return new ApiResult<string> { Success = false, Message = "Email is required", StatusCode = "400" };
        }

        if (request.Roles == null || !request.Roles.Any())
        {
            return new ApiResult<string> { Success = false, Message = "At least one role must be specified", StatusCode = "400" };
        }

        return new ApiResult<string> { Success = true };
    }

    public static Applicationuser MapToApplicationUser(CreateUserRequest request)
    {
        return new Applicationuser
        {
            UserName = request.Email, // Using Email as UserName since CreateUserRequest doesn't have UserName
            Email = request.Email,
            FirstName = request.FirstName ?? string.Empty,
            LastName = request.LastName ?? string.Empty,
            PhoneNumber = request.PhoneNumber,
            SchoolId = request.SchoolId,
            Gender = request.Gender,
            DOB = DateOnly.FromDateTime(request.DateOfBirth),
            DateOfJoin = DateOnly.FromDateTime(request.DateOfJoining),
            CreatedDate = DateTime.UtcNow,
            lastUpdatedDate = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public static async Task<List<string>> GetInvalidRoleIdsAsync(
        List<string> roleIds, 
        ApplicationDbContext context,
        CancellationToken cancellationToken = default)
    {
        var invalidRoles = new List<string>();
        
        foreach (var roleId in roleIds)
        {
            var roleExists = await context.Roles.AnyAsync(r => r.Id == roleId, cancellationToken);
            if (!roleExists)
            {
                invalidRoles.Add(roleId);
            }
        }
        
        return invalidRoles;
    }

    public static async Task<List<string>> GetInvalidRoleNamesAsync(
        List<string> roleNames, 
        RoleManager<IdentityRole> roleManager)
    {
        var invalidRoles = new List<string>();
        
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                invalidRoles.Add(roleName);
            }
        }
        
        return invalidRoles;
    }
}