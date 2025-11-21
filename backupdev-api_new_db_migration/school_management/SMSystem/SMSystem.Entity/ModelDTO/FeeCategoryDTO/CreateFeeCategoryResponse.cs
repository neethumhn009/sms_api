using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeCategoryDTO
{
    public class CreateFeeCategoryResponse
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public FeeCategoryType Type { get; set; }
        public string CategoryType {  get; set; }
        public string? Description { get; set; }
        public required int SchoolId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool Optional { get; set; } = false;


    }
}
