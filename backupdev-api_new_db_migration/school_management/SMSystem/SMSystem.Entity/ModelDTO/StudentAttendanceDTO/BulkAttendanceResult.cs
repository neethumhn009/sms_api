namespace SMSystem.Entity.ModelDTO.StudentAttendanceDTO
{
    /// <summary>
    /// Result of bulk attendance operation
    /// </summary>
    public class BulkAttendanceResult
    {
        /// <summary>
        /// Total number of records processed
        /// </summary>
        public int TotalProcessed { get; set; }

        /// <summary>
        /// Number of new records inserted
        /// </summary>
        public int Inserted { get; set; }

        /// <summary>
        /// Number of existing records updated
        /// </summary>
        public int Updated { get; set; }

        /// <summary>
        /// Number of records that had no changes
        /// </summary>
        public int Unchanged { get; set; }
    }
}
