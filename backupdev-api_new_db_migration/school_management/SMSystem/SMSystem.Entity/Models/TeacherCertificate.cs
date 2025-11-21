using NuGet.Packaging.Signing;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TeacherCertificate : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Teacher")]
        public string TeacherId { get; set; }
        public string? FileName { get; set; }
        public string FilePath { get; set; }
        public CertificateTypeEnum CertificateType { get; set; }
        public Teacher Teacher { get; set; }

    }
}
