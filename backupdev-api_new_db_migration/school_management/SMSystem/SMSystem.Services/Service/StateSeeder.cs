using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Extensions;
using Mono.TextTemplating;
using SMSystem.Entity.DatabaseContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Service
{
   public static class StateSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Step 1: Get existing states
            var existingStates = await context.nameofstates
                .Select(s => s.Name)
                .ToListAsync();

            // Step 2: Get new records that do not exist
            var statesToAdd = GetAllStateDefinitions()
                .Where(n => !existingStates.Contains(n.Name))
                .ToList();


            if (statesToAdd.Any())
            {
                await context.nameofstates.AddRangeAsync(statesToAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<nameofstates> GetAllStateDefinitions()
        {
            return new List<nameofstates>
            {
                // Indian States
                new nameofstates { Name = "N/A" },
                new nameofstates { Name = "Andhra Pradesh" },
                new nameofstates { Name = "Arunachal Pradesh" },
                new nameofstates { Name = "Assam" },
                new nameofstates { Name = "Bihar" },
                new nameofstates { Name = "Chhattisgarh" },
                new nameofstates { Name = "Goa" },
                new nameofstates { Name = "Gujarat" },
                new nameofstates { Name = "Haryana" },
                new nameofstates { Name = "Himachal Pradesh" },
                new nameofstates { Name = "Jharkhand" },
                new nameofstates { Name = "Karnataka" },
                new nameofstates { Name = "Kerala" },
                new nameofstates { Name = "Madhya Pradesh" },
                new nameofstates { Name = "Maharashtra" },
                new nameofstates { Name = "Manipur" },
                new nameofstates { Name = "Meghalaya" },
                new nameofstates { Name = "Mizoram" },
                new nameofstates { Name = "Nagaland" },
                new nameofstates { Name = "Odisha" },
                new nameofstates { Name = "Punjab" },
                new nameofstates { Name = "Rajasthan" },
                new nameofstates { Name = "Sikkim" },
                new nameofstates { Name = "Tamil Nadu" },
                new nameofstates { Name = "Telangana" },
                new nameofstates { Name = "Tripura" },
                new nameofstates { Name = "Uttar Pradesh" },
                new nameofstates { Name = "Uttarakhand" },
                new nameofstates { Name = "West Bengal" },

                // Union Territories
                new nameofstates { Name = "Andaman and Nicobar Islands" },
                new nameofstates { Name = "Chandigarh" },
                new nameofstates { Name = "Dadra and Nagar Haveli and Daman and Diu" },
                new nameofstates { Name = "Delhi" },
                new nameofstates { Name = "Jammu and Kashmir" },
                new nameofstates { Name = "Ladakh" },
                new nameofstates { Name = "Lakshadweep" },
                new nameofstates { Name = "Puducherry" }
            };
        }
    }
}

