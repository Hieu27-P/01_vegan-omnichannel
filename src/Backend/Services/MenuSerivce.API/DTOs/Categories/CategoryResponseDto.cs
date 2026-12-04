using MenuSerivce.API.Enums;

namespace MenuSerivce.API.DTOs.Categories
{
    public record CategoryResponseDto(
        long Id,
        string Name,
        int DisplayOrder,
        CategoryStatus Status,
        int ProductCount,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );
}
