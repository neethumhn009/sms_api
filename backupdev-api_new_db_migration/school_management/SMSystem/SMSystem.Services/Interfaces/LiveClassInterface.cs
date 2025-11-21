using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface LiveClassInterface
    {
        Task<List<LiveClass>> GetAllAsync();
        Task<LiveClass?> GetLiveClassByIdAsync(int id);
        Task<LiveClass> CreateLiveClassAsync(LiveClass LiveClass);
        Task<LiveClass> UpdateLiveClassAsync(int Id, LiveClass LiveClass);
        Task<LiveClass> DeleteLiveClassAsync(int id);
    }
}
