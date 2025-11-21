using SMSystem.Entity.Models;
using System.ComponentModel.DataAnnotations;

public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; }

    [Required]
    public string Message { get; set; }

    public string Sender { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; } = false;

    [Required]
    public string ParentId { get; set; }

    public Parent Parent { get; set; }
}
