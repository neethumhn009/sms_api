using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StoreProductDTO
{
    public class GetStoreProductDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public int DiscountPercentage { get; set; }

        public int StockQuantity { get; set; }

        public string? Size { get; set; }

        public Gender? Gender { get; set; }

        public string? Color { get; set; }

        public string? Material { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsTrending { get; set; }

        public bool IsActive { get; set; }

        public string? CategoryName { get; set; }

        public int CategoryId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
