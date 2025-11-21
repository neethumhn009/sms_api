using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusMaintainsDTO
{
    public class MonthlyBusExpenseDto
    {
        public string Month { get; set; }
        public decimal Maintenance { get; set; }
        public decimal Fuel { get; set; }
    }
}
