using MenuSerivce.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace MenuSerivce.API.DTOs.Products
{
    public record UpdateProductDto
    {
        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Range(1, long.MaxValue, ErrorMessage = "CategoryId không hợp lệ")]
        public long CategoryId { get; init; }

        [Required(ErrorMessage = "Tên món ăn không được để trống")]
        [MaxLength(150, ErrorMessage = "Tên món tối đa 150 ký tự")]
        public string Name { get; init; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
        public string? Description { get; init; }

        [Range(0, 100000000, ErrorMessage = "Giá món phải lớn hơn hoặc bằng 0")]
        public decimal Price { get; init; }

        [MaxLength(500)]
        public string? ImageUrl { get; init; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public ProductStatus Status { get; init; } = ProductStatus.Available;
    }
}
