using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces.Account
{
    public interface ISurveyInterface
    {
        Task<List<Survey>> GetAllSurveysAsync(int schoolId);
        Task<Survey?> GetSurveyByIdAsync(int id);
        Task<Survey> CreateSurveyAsync(Survey survey);
    }
}
