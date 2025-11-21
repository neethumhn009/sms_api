using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.ModelDTO.VerifyDTO;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces.UserManagement
{
    public interface IUserRepository
    {
        // Core CRUD operations
        Task<ApiResult<UserResponse>?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetAllUsersAsync(int schoolId, CancellationToken cancellationToken, UserStatus? statusFilter = null);
        Task<ApiResult<IEnumerable<UserResponse>>> GetAllTransportDriversAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetAllCaretakerAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetAllActiveTransportDriversAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetAllActiveCaretakerAsync(int schoolId, CancellationToken cancellationToken);

        Task<ApiResult<string>> AddUserAsync(CreateUserRequest user, CancellationToken cancellationToken);
        Task<ApiResult<string>> UpdateUserAsync(UpdateUserRequest user, CancellationToken cancellationToken);
        Task<ApiResult<string>> UpdateUserProfileByAdminAsync(Guid userId, UpdateUserByAdminRequest user, CancellationToken cancellationToken);
        Task<ApiResult<string>> DeleteUserAsync(Guid userId, CancellationToken cancellationToken);
        Task<ApiResult<bool>> UserExistsAsync(Guid userId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetInactiveUsersAsync(int schoolId, CancellationToken cancellationToken);
        // Task<ApiResult<string>> VerifyUserDetailsAsync(List<VerifyFieldDto> verifications, string adminId, CancellationToken cancellationToken);
        // Task<ApiResult<IEnumerable<UserVerificationDetailsDto>>> GetUserVerificationDetailsAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<TeachingStaffListResponseDto>> ListTeachingStaffAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<NonTeachingStaffListResponseDto>> ListNonTeachingStaffAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<string>> UserStatusUpdateAsync(string userId, UserStatusDto userStatus, CancellationToken cancellationToken, string? adminId = null);

        // Bulk email sent
        Task<ApiResult<string>> SendBulkEMailAsync(int schoolId, BulkUserMailSentRequest emails, CancellationToken cancellationToken, string? adminId = null);


        //bulk import
        Task<ApiResult<string>> ImportUsersAsync(IFormFile file, int schoolId, CancellationToken cancellationToken);


        

        // Performance-optimized methods for internal/external APIs
        Task<ApiResult<object>> GetUsersPagedAsync(int pageNumber = 1, int pageSize = 20, bool includeRoles = true, string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<ApiResult<UserResponse>?> GetUserByIdLightweightAsync(Guid userId, CancellationToken cancellationToken);
        Task<ApiResult<IEnumerable<UserResponse>>> GetUsersByIdsAsync(IEnumerable<Guid> userIds, bool includeRoles = true, CancellationToken cancellationToken = default);
        Task<ApiResult<EventListResponse>> GetUserEventsAsync(int schoolId, CancellationToken cancellationToken);
        // Task<ApiResult<NotifyMissingInfoResult>> NotifyUsersWithMissingProfileDataAsync(NotifyMissingInfoRequest request, string adminId, CancellationToken cancellationToken);
    }
}