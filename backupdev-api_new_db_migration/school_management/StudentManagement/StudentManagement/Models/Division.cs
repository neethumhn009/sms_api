using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Division
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public int ClassId { get; set; }

        //navigation property
        public Class ClassData { get; set; } = new Class();
    }
}
