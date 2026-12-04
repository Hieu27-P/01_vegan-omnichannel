using System;
using System.Collections.Generic;

namespace MenuSerivce.API.Models;

public partial class OptionGroup
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    /// <summary>
    /// Active | Inactive
    /// </summary>
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Option> Options { get; set; } = new List<Option>();

    public virtual ICollection<ProductOptionGroup> ProductOptionGroups { get; set; } = new List<ProductOptionGroup>();
}
