using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.categoryDTO
{
    public class CreatecategoryDTO { 
    [Required(ErrorMessage ="LeaveCategory required")]
        public string name { get; set; }
    }
}
