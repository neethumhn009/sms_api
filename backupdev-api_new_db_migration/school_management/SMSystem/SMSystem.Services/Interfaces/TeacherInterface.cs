using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface TeacherInterface
    {
        Task<List<Teacher>> GetAllAsync();
        Task<Teacher?> GetTeacherByIdAsync(string id);

        Task<Teacher> CreateTeacherAsync(Teacher _teacher);

        Task<Teacher?> UpdateTeacherAsync(string id, Teacher _teacher);

        Task<Teacher?> DeleteTeacherAsync(string id);
        Task<bool> MarkNotificationAsReadAsync(int notificationId);
    }
}
