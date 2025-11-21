using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface CaretakerInterface
    {
        Task<Applicationuser> Createcaretakerforvehicles(Applicationuser _care);
        Task<List<Applicationuser>?> GetCaretakersBySchoolIdAsync(int schoolId);
        Task<List<Applicationuser>?> GetCaretakersbyStatusSchoolId(int schoolId);
        Task<Applicationuser?> GetcaretakerbyId(string Id);
        Task<Applicationuser?> UpdatecaretakerbyIdAsync(string Id, Applicationuser _care);
        Task<Applicationuser?> DeleteCaretakerAsync(string id);
    }
}
