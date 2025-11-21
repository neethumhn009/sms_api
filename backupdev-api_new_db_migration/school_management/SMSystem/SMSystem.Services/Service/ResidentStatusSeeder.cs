using Microsoft.EntityFrameworkCore;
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
    public static class ResidentStatusSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var existing = await context.Residentstatuses
                .Select(n => n.Name)
                .ToListAsync()
               ;

            var toAdd = GetAllResidentStatusDefinitions()
                           .Where(m => !existing.Contains(m.Name))
                           .ToList();

            if (toAdd.Any())
            {
                await context.Residentstatuses.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<ResidentStatuses> GetAllResidentStatusDefinitions()
        {
            return new List<ResidentStatuses>
            {    new ResidentStatuses { Name = "N/A", Description = "nil" },
                new ResidentStatuses { Name = "OCI", Description = "Overseas Citizen of India" },
                new ResidentStatuses { Name = "PIO", Description = "Person of Indian Origin" },
                new ResidentStatuses { Name = "NRI", Description = "Non-Resident Indian — Indian citizens living outside India, usually on a long-term visa." },
                new ResidentStatuses { Name = "Foreign National", Description = "Students holding passports of other countries (not India) with valid residency/visa." },
                new ResidentStatuses { Name = "Diplomat", Description = "Children of diplomats or embassy staff living in India temporarily." },
                new ResidentStatuses{ Name = "Refugee", Description = "Students recognized as refugees or stateless, with valid documents for schooling." },
                new ResidentStatuses { Name = "Other", Description = "Any other residency type not covered above." }
            };
        }
    }
}

