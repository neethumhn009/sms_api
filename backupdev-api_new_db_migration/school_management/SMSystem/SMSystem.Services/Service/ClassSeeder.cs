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
   public static class ClassSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var schools = await context.Schools.ToListAsync();

            foreach (var school in schools)
            {
                var exists = await context.Classes
                    .AnyAsync(c => c.SchoolId == school.Id && c.Name == "N/A");

                if (!exists)
                {
                    var defaultClass = new Class
                    {
                        Name = "N/A",
                        Stream = "N/A",
                        SchoolId = school.Id
                    };

                    await context.Classes.AddAsync(defaultClass);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
