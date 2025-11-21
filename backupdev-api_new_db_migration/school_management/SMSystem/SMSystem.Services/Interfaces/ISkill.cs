using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISkill
    {
        Task<List<Skill>> GetAllAsync(int schoolId);
        Task<Skill?> GetSkillByIdAsync(int Id);
        Task<Skill> CreateSkillAsync(Skill skill);
        Task<Skill?> UpdateSkillAsync(int Id, Skill skill);
        Task<Skill?> DeleteSkillAsync(int Id);
    }
}
