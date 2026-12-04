using MenuSerivce.API.DTOs.Products;
using MenuSerivce.API.Enums;
using MenuSerivce.API.Models;

namespace MenuService.API.DTOs.Products
{
    public static class ProductMappingExtensions
    {
        public static ProductResponseDto ToResponseDto(this Product entity, string? categoryName = null)
        {
            var status = Enum.TryParse<ProductStatus>(entity.Status, true, out var parsedStatus)
                ? parsedStatus
                : ProductStatus.Inactive;

            return new ProductResponseDto(
                entity.Id,
                entity.CategoryId,
                categoryName ?? entity.Category?.Name,
                entity.Code,
                entity.Name,
                entity.Description,
                entity.Price,
                entity.ImageUrl,
                status,
                entity.CreatedAt,
                entity.UpdatedAt
            );
        }

        public static Product ToEntity(this CreateProductDto dto)
        {
            var now = DateTime.UtcNow;
            return new Product
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                ImageUrl = dto.ImageUrl?.Trim(),
                Status = dto.Status.ToString(),
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        public static void UpdateFromDto(this Product entity, UpdateProductDto dto)
        {
            entity.CategoryId = dto.CategoryId;
            entity.Name = dto.Name.Trim();
            entity.Description = dto.Description?.Trim();
            entity.Price = dto.Price;
            entity.ImageUrl = dto.ImageUrl?.Trim();
            entity.Status = dto.Status.ToString();
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}