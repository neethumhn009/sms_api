using SMSystem.Entity.ModelDTO.ParentDTO;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class StudentBulkImportDto
    {
        public required CreateStudentDTO StudentData { get; set; }
        public required CreateParentDTO PrimaryParent { get; set; }
        public CreateParentDTO? SecondaryParent { get; set; }
    }
}
