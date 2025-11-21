using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface TextbookInterface
    {
        Task<List<Textbook>> GetAllAsync(int schoolId);
        Task<Textbook?> GetTextbookByIdAsync(int id);

        Task<Textbook> CreateTextbookAsync(Textbook _teacher);

        Task<Textbook?> UpdateTextbookAsync(int id, Textbook _teacher);

        Task<Textbook?> DeleteTextbookAsync(int id);
        Task<List<Textbook>> GetAllByClassAndDivisionAsync(int classId, int divisionId, int schoolId);
        Task<Textbook?> FindByNameAndAuthorAsync(string textbookName, string author,int classId,int DivisionId);


    }
}
