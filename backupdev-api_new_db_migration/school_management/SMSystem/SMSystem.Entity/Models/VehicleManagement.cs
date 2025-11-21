using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models;

public class VehicleManagement
{
    [Key]
    public int Id { get; set; }
    public int schoolId { get; set; }
    public string vehicleNumber { get; set; }
    public VehicleType type { get; set; }
    public string? registrationNumber { get; set; }
    //public VehicleModel? model { get; set; }
    public string? VehicleModel { get; set; }
    public DateOnly? manufacturedate { get; set; }
    public string? VehicleMake {  get; set; }
    public int seatcapacity { get; set; }
    public DateOnly? lastServiceDate { get; set; }
    public DateOnly? nextServiceDueDate { get; set; }
    public string? insuranceNO { get; set; }
    public DateOnly? insuranceExpiryDate { get; set; }
    public string? pollutionControlCertificateNO { get; set; }
    public DateOnly? PUCExpiryDate { get; set; }
    public fueltype? fueltype { get; set; }
    public string? odometerReading { get; set; } = null;
    public string vehicleRegistrationDoc { get; set; } = string.Empty;
    public string insuranceDocument { get; set; } = string.Empty;
    public string PUCcertificates { get; set; } = string.Empty;
    public string? fitnesscertificate { get; set; } = string.Empty;
    public string? driversLicense { get; set; } = string.Empty;
    public string Status { get; set; }
    public string? BusImageName { get; set; }
    [NotMapped]
    public IFormFile? BusImageFile { get; set; }
    //Navigation Property
    public School? School { get; set; }
    public ICollection<AssignFleet>? AssignBuses { get; set; }
    public ICollection<PickupPoint>? PickupPoint { get; set; }
    public ICollection<BusRoutes>? BusRoutes { get; set; }
    public ICollection<TransportAttendance>? TransportAttendance { get; set; }
    public ICollection<BusMaintains>? BusMaintains { get; set; }
    //public ICollection<Caretaker>? caretakers { get; set; }
    public ICollection<Applicationuser>? DriverManagement { get; set; }
    public virtual ICollection<DeviceManagement>? DeviceManagement { get; set; }
    public virtual ICollection<DeviceRFID>? DeviceRFID { get; set; }
}
