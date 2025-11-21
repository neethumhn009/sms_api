using SMSystem.Entity.ModelDTO.StoreProductDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StoreProductMapper
    {
   
        public static GetStoreProductDto ToGetStoreProductDto(this StoreProduct product)
        {
            return new GetStoreProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                DiscountPercentage = product.DiscountPercentage,
                StockQuantity = product.StockQuantity,
                Size = product.Size,
                Gender = product.Gender,
                Color = product.Color,
                Material = product.Material,
                ImageUrl = product.ImageUrl,
                IsTrending = product.IsTrending,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }


        public static StoreProduct ToCreateStoreProduct(this StoreProductCreateDto dto)
        {
            return new StoreProduct
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                DiscountPrice = dto.DiscountPrice,
                DiscountPercentage = dto.DiscountPercentage,
                StockQuantity = dto.StockQuantity,
                Size = dto.Size,
                Gender = dto.Gender,
                Color = dto.Color,
                Material = dto.Material,
                IsTrending = dto.IsTrending,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };
        }


        public static void UpdateEntity(this StoreProductUpdateDto dto, StoreProduct entity)
        {
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.DiscountPrice = dto.DiscountPrice;
            entity.DiscountPercentage = dto.DiscountPercentage;
            entity.StockQuantity = dto.StockQuantity;
            entity.Size = dto.Size;
            entity.Gender = dto.Gender;
            entity.Color = dto.Color;
            entity.Material = dto.Material;
            entity.IsTrending = dto.IsTrending;
            entity.IsActive = dto.IsActive;
            entity.CategoryId = dto.CategoryId;
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
