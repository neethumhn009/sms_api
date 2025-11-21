using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface SocialContactInterface
    {
        Task<List<SocialContact>> GetAllAsync(int schoolId);
        Task<SocialContact?> GetSocialContactByIdAsync(int id);
        Task<List<SocialContact>> GetByStudentid(int studentId, int schoolId);
        Task<SocialContact> CreateSocialContactAsync(SocialContact _SocialContact);
        Task<SocialContact?> UpdateSocialContactAsync(int id, SocialContact _SocialContact);
        Task<string?> DeleteSocialContactAsync(int id);
    }
}
