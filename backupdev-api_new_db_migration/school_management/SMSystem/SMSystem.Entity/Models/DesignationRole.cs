
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models;

public class DesignationRole
{
    [Key]
    public int Id { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public int DesignationId { get; set; }
}
