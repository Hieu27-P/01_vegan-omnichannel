using System;
using System.Collections.Generic;

namespace MenuSerivce.API.Models;

public partial class Category
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public int DisplayOrder { get; set; }

    /// <summary>
    /// Active | Inactive
    /// </summary>
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
