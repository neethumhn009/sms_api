using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.AdminDTO;
using SMSystem.Entity.ModelDTO.UserDTO;

namespace SMSystem.Services.Interfaces
{
    public interface ILoginRepository
    {
        Task<ApiResult<LoginResponse>> LoginAsync(LoginDTO loginRequest, CancellationToken cancellationToken);
        Task<ApiResult<string>> ResendCredentials(ResendCredentialsDto resendCredentialsDto, CancellationToken cancellationToken);
    }
}