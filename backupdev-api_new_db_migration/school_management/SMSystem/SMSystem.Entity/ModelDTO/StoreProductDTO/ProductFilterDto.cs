using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StoreProductDTO
{
    public class ProductFilterDto
    {
        public string? Size { get; set; }
        public Gender? Gender { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }
    }
}
