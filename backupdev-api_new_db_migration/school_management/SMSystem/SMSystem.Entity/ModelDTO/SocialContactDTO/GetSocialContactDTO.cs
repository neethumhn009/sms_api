using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SocialContactDTO
{
    public class GetSocialContactDTO
    {
        public int Id { get; set; }
        public string ContactName { get; set; }
        public string Description { get; set; }
        public string MobileNumber { get; set; }
        public int StudentId { get; set; }
        public int? SchoolId { get; set; }
    }
}
