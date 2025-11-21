using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces.Account;

namespace SMSystem.Services.Repository
{
    public class SurveyRepository : ISurveyInterface
    {
        private readonly ApplicationDbContext _context;

        public SurveyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Survey>> GetAllSurveysAsync(int schoolId)
        {
            return await _context.Survey.Where(s => s.SchoolId == schoolId).ToListAsync();
        }

        public async Task<Survey?> GetSurveyByIdAsync(int id)
        {
            return await _context.Survey.FirstOrDefaultAsync(s => s.SurveyId == id);
        }

        public async Task<Survey> CreateSurveyAsync(Survey survey)
        {
            await _context.Survey.AddAsync(survey);
            await _context.SaveChangesAsync();
            return survey;
        }
    }
}
