using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service
{
    public static class FeeAdjustmentTypeSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var existing = await context.FeeAdjustmentTypeSet
                .Select(x => x.FeeAdjustType)
                .ToListAsync();

            var toAdd = GetAllDefinitions()
                .Where(x => !existing.Contains(x.FeeAdjustType))
                .ToList();

            if (toAdd.Any())
            {
                await context.FeeAdjustmentTypeSet.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static List<StudentFeeAdjustmentType> GetAllDefinitions()
        {
            return new List<StudentFeeAdjustmentType>
            {
                new StudentFeeAdjustmentType
                {
                    FeeAdjustType = FeeAdjustType.Discount,
                    FeeAdjustmentNature = "Subtract",
                    Description = "-",
                    IsActive = true
                },
                new StudentFeeAdjustmentType
                {
                    FeeAdjustType = FeeAdjustType.Waiver,
                    FeeAdjustmentNature = "Subtract",
                    Description = "-",
                    IsActive = true
                },
                new StudentFeeAdjustmentType
                {
                    FeeAdjustType = FeeAdjustType.Correction,
                    FeeAdjustmentNature = "Addition",
                    Description = "+",
                    IsActive = true
                },
                new StudentFeeAdjustmentType
                {
                    FeeAdjustType = FeeAdjustType.ExtraCharge,
                    FeeAdjustmentNature = "Addition",
                    Description = "+",
                    IsActive = true
                },
                new StudentFeeAdjustmentType
                {
                    FeeAdjustType = FeeAdjustType.RoundOff,
                    FeeAdjustmentNature = "Round",
                    Description = "RoundOff",
                    IsActive = true
                }
            };
        }
    }
}
