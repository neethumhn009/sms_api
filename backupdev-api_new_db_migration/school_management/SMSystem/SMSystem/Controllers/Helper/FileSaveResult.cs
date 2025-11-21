using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models;

namespace SMSystem.Controllers.Helper
{
    public class FileSaveResult
    {
        public string ProfileImagePath { get; set; }
        public string ResumePath { get; set; }
         public string QualificationCertificates { get; set; }

        public FileSaveResult(string profileImagePath, string resumePath , string qualificationCertificate)
        {
            ProfileImagePath = profileImagePath;
            ResumePath = resumePath;
            QualificationCertificates = qualificationCertificate;
        }

        public List<TeacherCertificate> GetAllCertificates()
        {
            var certificates = new List<TeacherCertificate>();

            certificates.AddRange(QualificationCertificates.Select(cert => new TeacherCertificate
            {
                FileName = cert.ToString(),
                FilePath = $"Uploads/QualificationCertificates/{cert}",
                CertificateType = CertificateTypeEnum.Qualification
            }));

            return certificates;
        }
    }
}
