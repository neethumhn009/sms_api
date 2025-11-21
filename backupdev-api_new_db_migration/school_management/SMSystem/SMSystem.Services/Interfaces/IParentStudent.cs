using SMSystem.Entity.ModelDTO.ParentStudentDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IParentStudent
    {
        Task<Parent> GetParent(int Id);
        Task<Parent> GetLoginParent(int Id);
        Task<List<GetStudentParentDto>> GetParents(int studentId);

        Task<ParentDetailsResponse> PrefetchParentDetailsAsync(string email, CancellationToken cancellationToken);
    }
}
