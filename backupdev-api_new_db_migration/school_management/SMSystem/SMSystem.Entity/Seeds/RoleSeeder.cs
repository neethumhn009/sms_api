using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Entity.Seeds;

public static class RoleSeeder
{
    public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
    {
        // Get all existing role IDs from the database
        var existingRoles = await roleManager.Roles.Select(r => r.NormalizedName).ToListAsync();

        // Determine which roles are missing
        var rolesToAdd = GetAllRoleDefinitions()
            .Where(r => !existingRoles.Contains(r.NormalizedName))
            .ToList();

        // Create the missing roles
        foreach (var role in rolesToAdd)
        {
            await roleManager.CreateAsync(role);
        }


    }

    private static List<IdentityRole> GetAllRoleDefinitions()
    {
        return new List<IdentityRole>
        {
            
            // Predefined main roles
            // new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
            // new IdentityRole { Name = "Teacher", NormalizedName = "TEACHER" },
            // new IdentityRole { Name = "Staff", NormalizedName = "STAFF" },
            // new IdentityRole { Name = "TransportAdmin", NormalizedName = "TRANSPORTADMIN" },
            // new IdentityRole { Name = "Driver", NormalizedName = "DRIVER" },
            // new IdentityRole { Name = "Accountant", NormalizedName = "ACCOUNTANT" },
            new IdentityRole { Name = "super_admin", NormalizedName = "SUPER_ADMIN" },
            new IdentityRole { Name = "Parent", NormalizedName = "PARENT" },
            new IdentityRole { Name = "it_head", NormalizedName = "IT_HEAD" },
            new IdentityRole { Name = "guardian", NormalizedName = "GUARDIAN" },
            new IdentityRole { Name = "hrms_user", NormalizedName = "HRMS_USER" },
            new IdentityRole { Name = "hrms_admin", NormalizedName = "HRMS_ADMIN" },
            new IdentityRole { Name = "library_user", NormalizedName = "LIBRARY_USER" },
            new IdentityRole { Name = "library_admin", NormalizedName = "LIBRARY_ADMIN" },
            // new IdentityRole { Name = "teacher_acadamic_user", NormalizedName = "TEACHER_ACADAMIC_USER" },
            new IdentityRole { Name = "teacher_academic_admin", NormalizedName = "TEACHER_ACADEMIC_ADMIN" },
            new IdentityRole { Name = "security_admin", NormalizedName = "SECURITY_ADMIN" },
            new IdentityRole { Name = "security_user", NormalizedName = "SECURITY_USER" },
            new IdentityRole { Name = "transport_admin", NormalizedName = "TRANSPORT_ADMIN" },
            new IdentityRole { Name = "transport_driver", NormalizedName = "TRANSPORT_DRIVER" },
            new IdentityRole { Name = "transport_caretaker", NormalizedName = "TRANSPORT_CARETAKER" },
            new IdentityRole { Name = "finance_account_user", NormalizedName = "FINANCE_ACCOUNT_USER" },
            new IdentityRole { Name = "finance_account_admin", NormalizedName = "FINANCE_ACCOUNT_ADMIN" },
            new IdentityRole { Name = "visitor_admin", NormalizedName = "VISITOR_ADMIN" },
            new IdentityRole { Name = "visitor_user", NormalizedName = "VISITOR_USER" },
            new IdentityRole { Name = "asset_admin", NormalizedName = "ASSET_ADMIN" },
            new IdentityRole { Name = "asset_user", NormalizedName = "ASSET_USER" },
            new IdentityRole { Name = "mis_admin", NormalizedName = "MIS_ADMIN" }

        };

    }
}
