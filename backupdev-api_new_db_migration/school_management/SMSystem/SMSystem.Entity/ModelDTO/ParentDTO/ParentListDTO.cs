using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
   public class ParentListDTO
    {
        public string Id { get; set; }          // From AspNetUsers
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RelationShip Relationship { get; set; }   // 0 = Father, 1 = Mother, etc.
        public string Role { get; set; } = "Parent";
        public string AlternatePhoneNumber { get; set; }
          public bool? isParentLoginRequired { get; set; }
        public List<StudentDTO> Children { get; set; }
    }
    public class StudentDTO
    {
        public int StudentId { get; set; }
        public string Name { get; set; }        // FullName (First + Last)
        public string Class { get; set; }
        public string Division { get; set; }
    }
}
