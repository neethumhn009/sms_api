
using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
    public class AssignFleet
    {
        [Key]
        public int AssignFleetId { get; set; }
        [ForeignKey("vehicleManagement")]
        public int BusId { get; set; }
        [ForeignKey("User")]
        public string? DriverId { get; set; }
        [ForeignKey("User")]
        public string? CaretakerId { get; set; }

        // Navigation Properties
        public virtual VehicleManagement? Bus { get; set; }
        public virtual Applicationuser? Driver { get; set; }
        public virtual Applicationuser? Caretaker { get; set; }
        //public virtual Applicationuser? Caretaker { get; set; }

    }
}
