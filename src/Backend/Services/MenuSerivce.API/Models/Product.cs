using System;
using System.Collections.Generic;

namespace MenuSerivce.API.Models;

public partial class Product
{
    public long Id { get; set; }

    public long CategoryId { get; set; }

    /// <summary>
    /// Mã món nhanh cho thu ngân, mã viết tắt
    /// </summary>
    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    /// <summary>
    /// Available | OutOfStock | Inactive
    /// </summary>
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ProductOptionGroup> ProductOptionGroups { get; set; } = new List<ProductOptionGroup>();
}
