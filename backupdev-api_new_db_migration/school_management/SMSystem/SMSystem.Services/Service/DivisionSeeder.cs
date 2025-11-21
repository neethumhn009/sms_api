using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Services.Service
{
    public static class DivisionSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var schools = await context.Schools.ToListAsync();

            foreach (var school in schools)
            {
                // Find the "N/A" class for this school
                var defaultClass = await context.Classes
                    .FirstOrDefaultAsync(c => c.SchoolId == school.Id && c.Name == "N/A");

                if (defaultClass != null)
                {
                    var exists = await context.Divisions
                        .AnyAsync(d => d.ClassId == defaultClass.ClassId && d.Name == "N/A");

                    if (!exists)
                    {
                        var defaultDivision = new Division
                        {
                            Name = "N/A",
                            Location = "N/A",
                            RoomNumber = "N/A",
                            Capacity = 0,
                            ClassId = defaultClass.ClassId
                        };

                        await context.Divisions.AddAsync(defaultDivision);
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
