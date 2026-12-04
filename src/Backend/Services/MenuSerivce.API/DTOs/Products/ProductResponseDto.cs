using MenuSerivce.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace MenuSerivce.API.DTOs.Products
{
    public record ProductResponseDto(
        long Id,
        long CategoryId,
        string? CategoryName,
        string? Code,
        string Name,
        string? Description,
        decimal Price,
        string? ImageUrl,
        ProductStatus Status,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );
}
