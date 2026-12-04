using MenuSerivce.API.DTOs.Categories;
using MenuSerivce.API.Enums;
using MenuSerivce.API.Models;

namespace MenuService.API.DTOs.Categories
{
    public static class CategoryMappingExtensions
    {
        public static CategoryResponseDto ToResponseDto(this Category entity)
        {
            var status = Enum.TryParse<CategoryStatus>(entity.Status, true, out var parsedStatus)
                ? parsedStatus
                : CategoryStatus.Inactive;

            return new CategoryResponseDto(
                entity.Id,
                entity.Name,
                entity.DisplayOrder,
                status,
                entity.Products?.Count ?? 0,
                entity.CreatedAt,
                entity.UpdatedAt
            );
        }

        public static Category ToEntity(this CreateCategoryDto dto)
        {
            var now = DateTime.UtcNow;
            return new Category
            {
                Name = dto.Name.Trim(),
                DisplayOrder = dto.DisplayOrder,
                Status = dto.Status.ToString(),
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        public static void UpdateFromDto(this Category entity, UpdateCategoryDto dto)
        {
            entity.Name = dto.Name.Trim();
            entity.DisplayOrder = dto.DisplayOrder;
            entity.Status = dto.Status.ToString();
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}