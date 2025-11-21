namespace SMSystem.Entity.ModelDTO.StaffAttendanceDTO
{
    public class StaffAttendanceQuery
    {
        public DateTime Date { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
    }
}
