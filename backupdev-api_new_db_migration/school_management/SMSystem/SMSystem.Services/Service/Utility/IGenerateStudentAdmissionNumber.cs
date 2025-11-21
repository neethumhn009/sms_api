using SMSystem.Entity.Models;

namespace SMSystem.Services.Service.Utility
{
    public interface IGenerateStudentAdmissionNumber
    {
        public Task<string> GenerateAdmissionNumberAsync(School school);
    }
}
