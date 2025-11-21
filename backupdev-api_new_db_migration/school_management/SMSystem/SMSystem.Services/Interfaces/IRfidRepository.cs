using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.RfidDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IRfidRepository
    {
        Task<ApiResult<RfidAssignmentResponse>> AssignRfidToPerson(int schoolId, RfidAssignmentRequest request, CancellationToken cancellationToken);

        Task<ApiResult<RfidAssignmentResponse>> BulkRfidAssignment(int schoolId, List<RfidAssignmentRequest> request, CancellationToken cancellationToken);

        //Student Rfid Assigment
        Task<ApiResult<List<StudentRfidResponse>>> ListStudentRfidAssignmentsAsync(int schoolId, StudentRfidQuery query, CancellationToken cancellationToken);

        //Staff Rfid Assigment
        Task<ApiResult<List<StffRfidResponse>>> ListStaffRfidAssignmentsAsync(int schoolId, CancellationToken cancellationToken);

        // Update RFID Status
        Task<ApiResult<RfidAssignmentResponse>> UpdateRfidStatusAsync(int schoolId, int assignmentId, bool status, CancellationToken cancellationToken);

        // Deactivate/Delete RFID Assignment
        Task<ApiResult<string>> DeactivateRfidAssignmentAsync(int schoolId, int assignmentId, CancellationToken cancellationToken);
    }

}