using SMSystem.Entity.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface LiveClassParentInterface
    {
        Task<List<Object>> GetAllAsync(int StudentId);
    }
}
