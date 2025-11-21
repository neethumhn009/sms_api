using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.TransportationModels;

public class TransportAdmin : Applicationuser
{
    [ForeignKey("AcademicYear")]
    public int? AcademicYearId { get; set; }

    public AcademicYear AcademicYear { get; set; }
}
