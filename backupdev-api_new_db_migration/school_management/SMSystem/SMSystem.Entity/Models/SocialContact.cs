using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SocialContact
    {
        public int Id { get; set; }
        public string ContactName { get; set; }
        public string Description { get; set; }
        public string MobileNumber { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public virtual Student? Student { get; set; }
        public virtual School? School { get; set; }
    }
}
