using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class ClassAccessory
    {
        [Key]
        public int ClassAccessoryId { get; set; }
        [ForeignKey("Class")]
        public int ClassId { get; set; }
        [ForeignKey("Division")]
        public int? DivisionId { get; set; }

        [ForeignKey("Accessory")]
        public int AccessoryId { get; set; }
        public int Quantity { get; set; }

        // Navigation Properties
        public virtual Class? Class { get; set; }
        public virtual Accessory? Accessory { get; set; }
        public virtual Division? Division { get; set; }

    }
}
