using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.ParentDTO;


namespace SMSystem.Services.Interfaces
{
    public interface IParentRepository
    {
        Task<List<ParentListDTO>> GetAllParentsAsync(int schoolId);
        Task<ApiResult<string>> SendBulkCredentialAsync(int schoolId, CancellationToken cancellationToken);
    }
}
