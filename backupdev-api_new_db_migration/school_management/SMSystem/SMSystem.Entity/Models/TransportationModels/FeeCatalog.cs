using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.TransportationModels;

public class FeeCatalog
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal MinimumDistanceRange { get; set; }
    public decimal MaximumDistanceRange { get; set; }
    public decimal Fee { get; set; }
    
    [ForeignKey("School")]
    public int SchoolId {get;set;}
    public virtual School? School { get; set; }
}
