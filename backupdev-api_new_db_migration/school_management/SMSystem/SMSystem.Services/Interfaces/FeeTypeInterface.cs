using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface FeeTypeInterface
    {
        Task<List<FeeType>> GetAllAsync(int schoolId);

        Task<FeeType?> GetFeeTypeByIdAsync(int Id);
        
        Task<FeeType> CreateFeeTypeAsync( FeeType feetype);

        Task<FeeType?> UpdateFeeTypeAsync(int Id, FeeType feetype);

        Task<FeeType?> DeleteFeeTypeAsync(int Id);

        //Task<bool?> PublishFeeType(int feetypeId, bool isPublish);
        Task<FeeType> GetFeeTypeByIdAndAcademicYearAsync(int  feeTypeId, int academicYearId);

        //Task<IEnumerable<FeeType>> GetFeeDetailsByStudentIdAsync(int studentId);


    }
}
