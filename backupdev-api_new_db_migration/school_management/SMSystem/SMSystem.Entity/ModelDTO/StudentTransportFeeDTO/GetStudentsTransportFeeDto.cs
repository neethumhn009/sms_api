namespace SMSystem.Entity.ModelDTO.StudentTransportFeeDTO;

public record class GetStudentsTransportFeeDto
{
    public int StudentId { get; set; }
    public string AdmissionPrefix { get; set; } = string.Empty;
    public string AdmissionNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string DivisionName { get; set; } = string.Empty;
    public string ParentFirstName { get; set; } = string.Empty;
    public string ParentMiddleName { get; set; } = string.Empty;
    public string ParentLastName { get; set; } = string.Empty;
    public string ParentContactNumber { get; set; } = string.Empty;
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public int? AllocationId { get; set; }
    public string AssignedBoardingPoint { get; set; } = string.Empty;
    public decimal StudentDistanceTravel { get; set; }
    public decimal AssignedTravelDistance { get; set; }
    public decimal? SlabFee { get; set; }
    public decimal FeeAdjustmentPercentage { get; set; }
    public decimal? AdjustedFee { get; set; }
    public decimal FinalFee { get; set; }

}
