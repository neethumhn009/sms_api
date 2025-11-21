using OfficeOpenXml.Export.HtmlExport;
using Razorpay.Api;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StoreProduct
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }

        public int DiscountPercentage { get; set; } = 0;

        public int StockQuantity { get; set; }
        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(20)]
        public Gender? Gender { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        [StringLength(100)]
        public string? Material { get; set; }

        public int SalesCount { get; set; } = 0;

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsTrending { get; set; } = false;
        [ForeignKey("Category")]
        public int CategoryId { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties


        public virtual StoreCategory Category { get; set; } = null!;
    }
}
