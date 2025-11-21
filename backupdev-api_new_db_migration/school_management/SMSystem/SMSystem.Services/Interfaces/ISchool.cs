using SMSystem.Entity.Common;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISchool
    {
        Task<School> RegisterSchoolAsync(School school);
        Task<School?> GetSchoolDetails(int Id);
        Task<School?> UpdateSchool(int Id, School school);
        Task<School?> DeleteSchool(int Id);
        Task<ApiResult<bool>> SchoolExistsAsync(int Id);
    }
}
