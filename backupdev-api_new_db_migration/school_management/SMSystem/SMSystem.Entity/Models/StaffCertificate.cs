using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class StaffCertificate: BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Staff")]
        public int StaffId { get; set; }
        public string? FileName { get; set; }
        public string FilePath { get; set; }
        public CertificateTypeEnum CertificateType { get; set; }
        public Staff Staff { get; set; }
    }
}
