using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using static SMSystem.Entity.ModelDTO.StudentDTO.MaximumStudentAgeAttribute;

namespace SMSystem.Services.Interfaces
{
    public interface StudentInterface
    {
        /* Using the ? for nullable reference type.  
         * It indicates that the reference type Class can have a null value. 
         * This is particularly useful in scenarios where the method might not find an instance corresponding to the provided id and thus needs to return null*/

        Task<Student?> CreateStudentsAsync(Student student);
        Task<GetAdmissionParentDto?> AddParentDetailsAsync(int schoolId, int studentId, AdmissionParentDto parentsDto);
        Task<Student?> AddContactDetailsAsync(int Id, Student student);
        Task<List<Student>?> GetSiblingsAsync(string parentId);
        Task<Student?> AddAcademicDetailsAsync(int Id, Student student);
        //Task<List<Student>> GetAllStudentAsync(int schoolId, int academicYearId);
        Task<List<GetStudentlistDTO>> GetAllStudentAsync(int schoolId, int academicYearId);
        Task<List<GetStudentBasicDto>> GetBasicStudentsAsync(int schoolId, int academicYearId);
        Task<PaginatedList<Student>> GetAllStudentAsyncPagination(int schoolId, int academicYearId, int pageIndex, int pageSize);
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> UpdateStudetAsync(int Id, Student student);
        Task<List<Student>?> GetStudentsByAcademicYearAsync(int schoolId, int academicYearId);
        Task<List<Student>> GetStudentsByTeacherIdAsync(string teacherId);
        Task<List<GetStudentsInDto>> GetStudentsByClassAndDivisionAsync(int classid, int divisionid);
        Task<List<GetStudentsClassInSchoolDto>> GetStudentsByClassDivisionYearSchoolAsync(int classId, int divisionId,int academicYearId,int schoolId);
        Task<Student?> DeleteStudentAsync(int studentId);
        Task<List<Student>> GetStudentsByParentId(string parentId);
        Task<List<GetStudentTeacherDto>> GetStudentTeachersAsync(int StudentId);
        Task<List<Student>> GetFilteredStudentsAsync(string filterType, DateTime? admissionDate);
        Task<List<Student>> SearchStudentsAsync(string? name, string? admissionNumber, string? studentCode);
        IQueryable<Student> GetAllStudentsQueryable();
        Task<List<GetStudentsInClassDto>> GetStudentsInClass(string teacherId, int classId, int divisionId);

        //Bulk Import
        Task<ImportResultDto> ImportStudentAsync(List<StudentBulkImportDto> students, int schoolId, int academicYearId);
        Task<List<StudentExamDTO>> GetStudentExamsAsync(int studentId,int academicyearId);
        Task<List<GetStudentTeachersDto>> GetTeachers(int studentId);
        Task<GetAdmissionParentDto?> UpdateParentDetailsAsync(int schoolId, int studentId, UpdateParentRequestDto dto);
        Task<byte[]> GenerateStudentParentExcelTemplateAsync(int schoolId);

        //Task<List<string>> ImportStudentsFromExcelAsync(IFormFile file, int schoolId, int academicYearId);
        Task<(bool success, List<string> errors)>ImportStudentsFromExcelAsync(IFormFile file, int schoolId);
        Task<List<ExportStudentParentDTO>> GetStudentsWithParentAndEmergencyDetailsAsync(int schoolId, int? academicyearId = null, int? classId = null, int? divisionId = null);
        
            

        Task<medicalinformation?> AddmedicalDetailsAsync(int Id, medicalinformation medInfo);
        Task<List<Nationality>> GetNationalitiesAsync();
        Task<List<MotherTongue>> GetMothertongueAsync();
        Task<List<Religion>> GetreligionAsync();
        Task<List<ResidentStatuses>> GetresidentstatusAsync();
        Task<List<Caste>> GetcasteAsync(int religionId);
        Task<List<nameofstates>> GetstatesAsync();
        Task<List<District>> GetDistrictsAsync(int stateId);
        Task<List<medicalinformation>> GetStudentMedicalinformationAsync(int studentId);
        Task<List<GetStudentlistDTO>> GetAllStudentV2Async(int schoolId, int academicYearId);
        DateOnly? ParseDateOnly(ExcelRange cell);
        Task<List<Student>> GetStudentsListByAcademicYearAsync(int schoolId, int academicYearId);
        Task<StudentProfileCompletionDTO> GetStudentProfileCompletionAsync(int studentId);
        Task<bool> UpdateStudentRollNumbersAsync(UpdateRollNumbersRequest request);


    }


}

