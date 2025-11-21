using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class BusJourneyConfigRepository : BusJourneyConfigInterface
    {
        private readonly ApplicationDbContext _context;

        public BusJourneyConfigRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BusJourneyConfig> AddAsync(BusJourneyConfig config)
        {
            _context.BusJourneyConfigs.Add(config);
            await _context.SaveChangesAsync();
            return config;
        }

        public async Task<BusJourneyConfig?> GetBySchoolIdAsync(int schoolId)
        {
            return await _context.BusJourneyConfigs
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();
        }
        public async Task<BusJourneyConfig?> GetConfigForDateAsync(DateTime date)
        {
            return await _context.BusJourneyConfigs
                .Where(cfg => cfg.CreatedAt.Date == date.Date)
                .FirstOrDefaultAsync();
        }
    }

}
