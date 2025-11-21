using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class GlobalSettings
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FieldName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(500)]
        public string FieldValue { get; set; } = string.Empty;
    }
}