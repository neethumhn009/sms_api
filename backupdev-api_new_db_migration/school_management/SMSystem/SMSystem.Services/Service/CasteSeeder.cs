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
    public static class CasteSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // First, make sure religions exist
            var religions = await context.Religions.ToListAsync();

            if (!religions.Any())
            {
                throw new Exception("Please seed religions first!");
            }

            var existing = await context.Castes
                .Select(n => n.Name)
                .ToListAsync()
               ;

            var toAdd = GetAllCasteDefinitions(religions)
                .Where(c => !existing.Contains(c.Name))
                .ToList();

            if (toAdd.Any())
            {
                await context.Castes.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<Caste> GetAllCasteDefinitions(List<Religion> religions)
        {
            // Example: find religion Id by name
            int hinduId = religions.FirstOrDefault(r => r.Name == "Hindu")?.Id
              ?? throw new Exception("Religion 'Hindu' not found. Please seed it first!");
            int muslimId = religions.FirstOrDefault(r => r.Name == "Muslim")?.Id
                          ?? throw new Exception("Religion 'Muslim' not found. Please seed it first!");
            int christianId = religions.FirstOrDefault(r => r.Name == "Christian")?.Id
                          ?? throw new Exception("Religion 'Christian' not found. Please seed it first!");
            int anid = religions.FirstOrDefault(r => r.Name == "N/A")?.Id
                          ?? throw new Exception("Religion 'N/A' not found. Please seed it first!");


            return new List<Caste>
        {
            new Caste { Name = "Brahmin",  ReligionId = hinduId },
            new Caste { Name = "Reddy", ReligionId = hinduId },
            new Caste { Name = "Nair", ReligionId = hinduId },
             new Caste { Name = "Theeyar / Thiyya", ReligionId = hinduId },
            new Caste { Name = "Vanniyar", ReligionId = hinduId },
            new Caste { Name = "Ezhava", ReligionId = hinduId },
            new Caste { Name = "Kaniyar", ReligionId = hinduId },
            new Caste { Name = "Chettiar", ReligionId = hinduId },
            new Caste { Name = "Pillai", ReligionId = hinduId },
            new Caste { Name = "Forward", ReligionId = muslimId },
            new Caste { Name = "Backward", ReligionId = muslimId },
            new Caste { Name = "Catholic", ReligionId = christianId },
            new Caste { Name = "Protestant", ReligionId = christianId },
              new Caste { Name = "Syrian Christian", ReligionId = christianId },
              new Caste{Name="N/A",ReligionId=anid}
        };
        }
    }
}
