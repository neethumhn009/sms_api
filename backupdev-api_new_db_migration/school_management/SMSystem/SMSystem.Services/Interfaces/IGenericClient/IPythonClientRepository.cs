
using SMSystem.Entity.Common;

namespace SMSystem.Services.Interfaces.IGenericClient
{
    public interface IPythonClientRepository
    {
        Task<ApiResult<T>> PostDataAsync<T>(string endpoint, object payload);
    }
}