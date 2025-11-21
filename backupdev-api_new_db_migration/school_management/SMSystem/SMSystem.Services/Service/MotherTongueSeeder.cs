using Microsoft.EntityFrameworkCore;

using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SMSystem.Services.Service
{
    public static class MotherTongueSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Step 1: Get existing mother tongue names
            var existing = await context.MotherTongues
                .Select(n => n.Name)
                .ToListAsync();

            // Step 2: Get new records that do not exist
            var toAdd = GetAllMotherTongueDefinitions()
                .Where(m => !existing.Contains(m.Name))
                .ToList();

            if (toAdd.Any())
            {
                await context.MotherTongues.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<MotherTongue> GetAllMotherTongueDefinitions()
        {
            return new List<MotherTongue>
            {   new MotherTongue { Name = "N/A" },
                new MotherTongue { Name = "Hindi" },
                new MotherTongue { Name = "Bengali" },
                new MotherTongue { Name = "Telugu" },
                new MotherTongue { Name = "Marathi" },
                new MotherTongue { Name = "Tamil" },
                new MotherTongue { Name = "Urdu" },
                new MotherTongue { Name = "Gujarati" },
                new MotherTongue { Name = "Kannada" },
                new MotherTongue { Name = "Odia" },
                new MotherTongue { Name = "Malayalam" },
                new MotherTongue { Name = "Punjabi" },
                new MotherTongue { Name = "Assamese" },
                new MotherTongue { Name = "Maithili" },
                new MotherTongue { Name = "Santali" },
                new MotherTongue { Name = "Kashmiri" },
                new MotherTongue { Name = "Nepali" },
                new MotherTongue { Name = "Konkani" },
                new MotherTongue { Name = "Sindhi" },
                new MotherTongue { Name = "Dogri" },
                new MotherTongue { Name = "Manipuri" },
                new MotherTongue { Name = "Bodo" },
                new MotherTongue { Name = "Sanskrit" },
                new MotherTongue { Name = "English" }
            };
        }
    }
}

