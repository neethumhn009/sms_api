namespace SMSystem.Entity.Models
{
    public class ClassTimetable
    {
        public int classtimetableId { get; set; }

        public string Day { get; set; }

        public string TimeFrom { get; set; }

        public string TimeTo { get; set; }


        public int classId { get; set; }
        public int schoolId { get; set; }
        public int? academicyearId { get; set; }


        public int divisionId { get; set; }
        public int subId { get; set; }


        public string teacherId { get; set; }

        //Navigation property

        public Class Class { get; set; }
        public Division division { get; set; }
        public Subject subject { get; set; }
        public Teacher teacher { get; set; }
        public School school { get; set; }
        public AcademicYear AcademicYear { get; set; }




    }

}
