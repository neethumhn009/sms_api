namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class GetClassDTO
    {

        public int ClassId { get; set; }
        public string? Name { get; set; } 
    }
    public class TeacherClassDivisionDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }

        //public int DivisionId { get; set; }
        //public string DivisionName { get; set; }
    }
    public class TeacherDivisionDTO
    {
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
    }
    public class TeacherSubjectDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string? SubjectTypeName { get; set; } = string.Empty;
    }


}
