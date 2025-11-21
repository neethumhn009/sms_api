
namespace SMSystem.Entity.ModelDTO.RfidDTO
{
    public class StudentRfidQuery
    {
        /// <summary>
        /// Class ID to filter students. Use 0 or omit to get all classes.
        /// </summary>
        public int ClassId { get; set; } = 0;
        
        /// <summary>
        /// Division ID to filter students. Use 0 or omit to get all divisions.
        /// </summary>
        public int DivisionId { get; set; } = 0;
        
        public DateTime? AssignedDate { get; set; }
    }
}