using MenuSerivce.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace MenuSerivce.API.DTOs.Categories
{
    public record UpdateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string Name { get; init; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Thứ tự hiển thị phải từ 0 đến 1000")]
        public int DisplayOrder { get; init; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public CategoryStatus Status { get; init; } = CategoryStatus.Active;
    }
}
