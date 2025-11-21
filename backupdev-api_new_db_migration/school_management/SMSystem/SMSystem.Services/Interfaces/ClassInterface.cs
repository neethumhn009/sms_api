using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ClassInterface
    {
        /* Using the ? for nullable reference type.  
         * It indicates that the reference type Class can have a null value. 
         * This is particularly useful in scenarios where the method might not find an instance corresponding to the provided id and thus needs to return null*/

        Task<List<Class>> GetAllAsync(int schoolId);
        Task<Class?> GetClassByIdAsync(int id);

        Task<Class> CreateClassAsync(Class _class);

        Task<Class?> UpdateClassAsync(int id, Class _class);

        Task<(string? result, bool isError)> DeleteClassAsync(int id);

        Task<string> AddSubjectToClassAsync(int classId, AddSubjectToClassDto subjects);
        Task<GetSubjectInClassDto> ListSubjectInClassAsync(int classId, int schoolId);

        Task<Class?> AddClassVersionTwoAsync(AddClassWithDivisionsDto classDto);
        Task<List<GetClassWithDivision>?> GetAllClassVersionTwoAsync(int schoolId);
        Task<Class?> GetClassDetailsVersionTwoAsync(int classId);
        Task<Class?> GetClassDivisionDetailsAsync(int classId, int divisionId);
        Task<Class?> UpdateClassVersionTwoAsync(int schoolId, UpdateClassWithDivisionsDto classDto);

        Task<TeacherClass> AssignTeacherToClass(AssignTeacherToClass assignTeacherToClass);
        Task<List<TeacherClass>?> TeacherClasses(string teacherId);
        Task<List<ClassAccessory>> GetDiivisonAccessoriesAsync(int classId, int divisionId);
        Task<List<ClassAccessory>> AddAccessoriesToRoomAsync(int classId, int divisionId, AddAccessoryToRoomDto accessoryDto);
        Task<List<ClassAccessory>> GetAccessoriesInRoomAsync(int classId, int divisionId);
        //Task<List<ClassAccessory>> UpdateAccessoriesToRoomAsync(int classId, int divisionId, UpdateAccessoryOfRoomDto accessoryDto);
        Task<ClassAccessory?> RemoveAccessoriesFromRoomAsync(int classId, int divisionId, int accessoryId);
        Task<Accessory?> GetAccessoriesbyId(int Id);
        Task<Accessory?> UpdateAccessoryDetailsAsync(int accessoryId, string accessoryName, int quantity);
        Task<bool> DeleteAccessoryAsync(int accessoryId);
        Task<List<TeacherClassDivisionDTO>> GetClassesAndDivisionsByTeacherIdAsync(string teacherId);
        Task<List<TeacherDivisionDTO>> GetDivisionsByTeacherAndClassAsync(string teacherId, int classId);
        Task<List<TeacherSubjectDTO>> GetSubjectsByTeacherClassAndDivisionAsync(string teacherId, int classId, int divisionId);
        Task<IEnumerable<ClassResponseDto>> GetClassesByStageAsync(int academicsStageId);
        Task<byte[]> GenerateClassDivisionExcelTemplateAsync(int schoolId);
        Task<byte[]> DownloadClassDivisionReportV2Async(int schoolId);
        Task<ExcelImportResultDto> UploadClassDivisionTemplateAsync(IFormFile file, int schoolId);


    }
}
