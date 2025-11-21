using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service
{
   public static class ReligionSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Get existing religion names from the database
            var existing = await context.Religions
                .Select(n => n.Name)
                .ToListAsync()
               ;
            // Prepare the religions to add that don't already exist
            var toAdd = GetAllReligionDefinitions()
                .Where(r => !existing.Contains(r.Name))
                .ToList();

            if (toAdd.Any())
            {
                await context.Religions.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<Religion> GetAllReligionDefinitions()
        {
            return new List<Religion>
        {              new Religion { Name = "N/A"},
            new Religion { Name = "Hindu"},
            new Religion { Name = "Muslim" },
            new Religion { Name = "Christian" },
            new Religion { Name = "Sikh" },
            new Religion { Name = "Buddhist" },
            new Religion { Name = "Jain" },
            new Religion { Name = "Other" }
        };
        }
    }
}
