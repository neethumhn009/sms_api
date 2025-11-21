using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Class
    {
        [Key]
        public int Id{ get; set; }
        [Required]
        public string Title { get; set; } = null!;

        // Navigation property
        public ICollection<Division> Divisions { get; set; } = new List<Division>();
    }
}
