using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models;

public class BusMaintains
{

    [Key]
    public int Id { get; set; }
    public required string ServiceTitle { get; set; }
    [ForeignKey("AcademicYear")]
    public int AcademicYearId { get; set; }
    public DateOnly ServiceDate { get; set; }
    public TimeOnly? ServiceTime { get; set; }
    public decimal? Price { get; set; }
    public  string? Category { get; set; }
    public string? Location { get; set; }

    [ForeignKey("vehicleManagement")]
    public int BusId { get; set; }
    public string? FileNameString {get;set;}

    [ForeignKey("School")]
    public int SchoolId { get; set; }
    public School? School { get; set; }
    public VehicleManagement? Bus{ get; set; }
    public virtual AcademicYear? AcademicYear { get; set; }


}
