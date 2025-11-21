using SMSystem.Entity.Models;

namespace SMSystem.Services.Service.Utility
{
    public interface IGenerateCode
    {
        public Task<string> GenerateCodeAsync(School school,int role); // int role 1 = student , 2 = teacher
        Task<long> GetLastStudentCodeAsync(School school);

    }
}
