using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models.TransportationModels;

public class FeeAdjustment
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("BusRoutes")]
    public int RouteId { get; set; }
    public decimal AdjustmentValue { get; set; }
    public FeeAdjustmentType AdjustmentType { get; set; }
    public string? Remarks { get; set; }


    [ForeignKey("School")]
    public int SchoolId { get; set; }
    public virtual School? School { get; set; }
    public virtual BusRoutes? BusRoutes { get; set; }

}

