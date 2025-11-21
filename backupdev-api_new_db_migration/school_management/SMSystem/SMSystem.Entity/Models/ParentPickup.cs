using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.Models
{
    public class ParentPickup
    {
        [Key]
        public int ParentPickupId { get; set; }
        public string Address { get; set; }

        [Required(ErrorMessage = "Route ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Route ID.")]
        public int RouteId { get; set; }

        [Required(ErrorMessage = "Pickup ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Pickup ID.")]
        public int PickupId { get; set; }

        [Required]
        public BusRoutes BusRoutes { get; set; } = null!;

        [Required]
        public BoardingPoint PickupPoint { get; set; } = null!;
    }
}
