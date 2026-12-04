using MenuSerivce.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace MenuSerivce.API.DTOs.Categories
{
    public record CreateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string Name { get; init; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Thứ tự hiển thị phải từ 0 đến 1000")]
        public int DisplayOrder { get; init; } = 0;

        public CategoryStatus Status { get; init; } = CategoryStatus.Active;
    }
}
