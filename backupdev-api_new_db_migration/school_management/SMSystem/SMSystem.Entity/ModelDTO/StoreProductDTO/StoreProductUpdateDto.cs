using System;
using SMSystem.Entity.Models.Shared;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StoreProductDTO
{
    public class StoreProductUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public int DiscountPercentage { get; set; }

        public int StockQuantity { get; set; }

        public string? Size { get; set; }

        public Gender? Gender { get; set; }

        public string? Color { get; set; }

        public string? Material { get; set; }

        public IFormFile? ImageUrl { get; set; }

        public bool IsTrending { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
