using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class Accessory
    {
        [Key]
        public int AccessoryId { get; set; }
        public string AccessoryName { get; set; }
        public string UnitType { get; set; }
        public virtual ICollection<ClassAccessory> ClassAccessories { get; set; }
    }
}
