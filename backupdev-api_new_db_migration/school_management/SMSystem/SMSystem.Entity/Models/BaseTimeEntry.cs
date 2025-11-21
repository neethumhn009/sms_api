namespace SMSystem.Entity.Models
{
    public abstract class BaseTimeEntry
    {
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; } = DateTime.Now;
    }
}
