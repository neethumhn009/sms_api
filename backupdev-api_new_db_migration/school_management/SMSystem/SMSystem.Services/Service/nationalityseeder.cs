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
    public static class nationalityseeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Step 1: Get existing nationalities
            var existingNationalities = await context.Nationalities
                .Select(n => n.Name)
                .ToListAsync();

            // Step 2: Get new records that do not exist
            var nationalitiesToAdd = GetAllNationalityDefinitions()
                .Where(n => !existingNationalities.Contains(n.Name))
                .ToList();

            if (nationalitiesToAdd.Any())
            {
                await context.Nationalities.AddRangeAsync(nationalitiesToAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<Nationality> GetAllNationalityDefinitions()
        {
            return new List<Nationality>
            {           new Nationality { Name = "N/A" }, 
                new Nationality { Name = "A/N" },
                new Nationality { Name = "Afghan" },
                new Nationality { Name = "Albanian" },
                new Nationality { Name = "Algerian" },
                new Nationality { Name = "American" },
                new Nationality { Name = "Andorran" },
                new Nationality { Name = "Angolan" },
                new Nationality { Name = "Argentinian" },
                new Nationality { Name = "Armenian" },
                new Nationality { Name = "Australian" },
                new Nationality { Name = "Austrian" },
                new Nationality { Name = "Bangladeshi" },
                new Nationality { Name = "Belgian" },
                new Nationality { Name = "Brazilian" },
                new Nationality { Name = "British" },
                new Nationality { Name = "Bulgarian" },
                new Nationality { Name = "Canadian" },
                new Nationality { Name = "Chinese" },
                new Nationality { Name = "Colombian" },
                new Nationality { Name = "Croatian" },
                new Nationality { Name = "Czech" },
                new Nationality { Name = "Danish" },
                new Nationality { Name = "Dutch" },
                new Nationality { Name = "Egyptian" },
                new Nationality { Name = "English" },
                new Nationality { Name = "Ethiopian" },
                new Nationality { Name = "Finnish" },
                new Nationality { Name = "French" },
                new Nationality { Name = "German" },
                new Nationality { Name = "Greek" },
                new Nationality { Name = "Hungarian" },
                new Nationality { Name = "Indian" },
                new Nationality { Name = "Indonesian" },
                new Nationality { Name = "Iranian" },
                new Nationality { Name = "Iraqi" },
                new Nationality { Name = "Irish" },
                new Nationality { Name = "Israeli" },
                new Nationality { Name = "Italian" },
                new Nationality { Name = "Japanese" },
                new Nationality { Name = "Jordanian" },
                new Nationality { Name = "Kenyan" },
                new Nationality { Name = "Kuwaiti" },
                new Nationality { Name = "Lebanese" },
                new Nationality { Name = "Libyan" },
                new Nationality { Name = "Malaysian" },
                new Nationality { Name = "Mexican" },
                new Nationality { Name = "Moroccan" },
                new Nationality { Name = "Nepalese" },
                new Nationality { Name = "New Zealander" },
                new Nationality { Name = "Nigerian" },
                new Nationality { Name = "Norwegian" },
                new Nationality { Name = "Pakistani" },
                new Nationality { Name = "Palestinian" },
                new Nationality { Name = "Peruvian" },
                new Nationality { Name = "Philippine" },
                new Nationality { Name = "Polish" },
                new Nationality { Name = "Portuguese" },
                new Nationality { Name = "Qatari" },
                new Nationality { Name = "Romanian" },
                new Nationality { Name = "Russian" },
                new Nationality { Name = "Saudi" },
                new Nationality { Name = "Scottish" },
                new Nationality { Name = "Singaporean" },
                new Nationality { Name = "Slovak" },
                new Nationality { Name = "Slovenian" },
                new Nationality { Name = "Somali" },
                new Nationality { Name = "South African" },
                new Nationality { Name = "South Korean" },
                new Nationality { Name = "Spanish" },
                new Nationality { Name = "Sri Lankan" },
                new Nationality { Name = "Sudanese" },
                new Nationality { Name = "Swedish" },
                new Nationality { Name = "Swiss" },
                new Nationality { Name = "Syrian" },
                new Nationality { Name = "Thai" },
                new Nationality { Name = "Tunisian" },
                new Nationality { Name = "Turkish" },
                new Nationality { Name = "Ukrainian" },
                new Nationality { Name = "Emirati" },
                new Nationality { Name = "Uruguayan" },
                new Nationality { Name = "Venezuelan" },
                new Nationality { Name = "Vietnamese" },
                new Nationality { Name = "Welsh" },
                new Nationality { Name = "Yemeni" },
                new Nationality { Name = "Zimbabwean" }
            };
        }
    }

}

