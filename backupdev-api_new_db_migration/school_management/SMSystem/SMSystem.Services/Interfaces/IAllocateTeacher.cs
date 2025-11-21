using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.AllocateTeacherDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Dtos.TeacherAllocation;
using SMSystem.Services.Repository;

namespace SMSystem.Services.Interfaces
{
    public interface IAllocateTeacher
    {
        Task<List<TeacherAllocation>> AllocateTeachersBulkAsync(AllocateTeacherBulkPOSTDto bulkDto, int schoolId);
        Task<List<AllocateTeacherGETDto>> GetAllTeacherAllocationsAsync(int schoolId, int? academicYearId);
        Task<List<AllocateTeacherGETDto>> GetTeacherAllocationsAsync(string teacherId, int schoolId, int? academicYearId);
        Task<TeacherAllocation> UpdateTeacherAllocationsAsync(AllocateTeacherPOSTDto allocateTeacherDto, int allocationId, int schoolId);
        Task<List<TeacherClassSubjectDTO>> GetTeacherAllocationsWithClassTeacherFlagAsync(string teacherId, int academicyearId);
        Task<TeacherAllocationCountDTO> GetTeacherAllocationCountAsync(string teacherId,int academicyearId);
        Task<HomeworkCountDTO> GetActiveHomeworkCountAsync(string teacherId, int academicYearId);
        Task<List<TeacherClassSubjectStudentCountDTO>> GetTeacherClassSubjectStudentCountAsync(string teacherId, int academicYearId);
        Task<List<TeacherClassStudentCountDTO>> GetTeacherClassStudentCountAsync(string teacherId, int academicYearId);
        Task<byte[]> GenerateTeacherAllocationTemplateAsync(int schoolId);
        Task<TeacherAllocationImportResult> ImportTeacherAllocationsAsync(IFormFile file, int schoolId,int academicYearId);
        /// <summary>
        /// Retrieves a flat list of teacher allocation details for a specific school and optional academic year.
        /// The result includes detailed information for each allocation such as teacher details, class,
        /// division, academic stage, subject, and additional metadata.
        /// </summary>
        /// <param name="schoolId">
        /// The unique identifier for the school whose teacher allocations are to be retrieved.
        /// </param>
        /// <param name="academicYearId">
        /// An optional parameter specifying the academic year for which the allocations should be retrieved.
        /// If null, allocations for all academic years will be included.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a list of
        /// <c>AllocateTeacherFlatGETDto</c> with specific details about teacher allocations.
        /// </returns>
        Task<List<SubjectTeacherAllocationFlatViewDto>> GetAllTeacherAllocationsFlatAsync(int schoolId,
            int? academicYearId);
    }
}

