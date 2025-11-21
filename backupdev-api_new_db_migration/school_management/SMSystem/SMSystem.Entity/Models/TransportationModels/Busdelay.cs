using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.TransportationModels
{
  public  class Busdelay: BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Driver")]
        public string driverId { get; set; }
        public virtual Applicationuser Driver { get; set; }
        public int busId { get; set; }
        public string busdelayreason { get; set; }
        public string Additionalreason { get; set; }
    }
}
