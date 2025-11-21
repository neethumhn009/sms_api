using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StreamDTO
{
   public class GetStreamDTO
    {
        public int Id { get; set; }
        public string StreamId { get; set; }
        public string StreamName { get; set; }
        public int AcademicstageId { get; set; }
        public int? SchoolId { get; set; }
    }
    public class GetStreamresponseDTO
    {
        public int Id { get; set; }
        public string StreamCode { get; set; }
        public string StreamName { get; set; }
        public int AcademicstageId { get; set; }
        public string AcademicstageName { get; set; }
        public int? SchoolId { get; set; }
    }
    public class exportstreamDTO
    {
        public string streamcode { get; set; }
        public string streamname { get; set; }
        public string Academicstage { get; set; }
    }
}
