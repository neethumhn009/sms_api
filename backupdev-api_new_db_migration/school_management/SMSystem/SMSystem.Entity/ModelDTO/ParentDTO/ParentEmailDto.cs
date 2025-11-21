using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class ParentEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
