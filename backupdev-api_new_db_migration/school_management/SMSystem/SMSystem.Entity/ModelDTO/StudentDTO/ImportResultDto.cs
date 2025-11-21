namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class ImportResultDto
    {
        public int SuccessCount { get; set; }
        public List<ImportFailedCase> FailedRows { get; set; } = new();
        public string ErrorMessage { get; set; }
    }
    public class ImportFailedCase
    {

        public string StudentName { get; set; }
        public string Reason { get; set; }
    }
}
