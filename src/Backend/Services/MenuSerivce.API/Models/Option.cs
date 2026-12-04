using System;
using System.Collections.Generic;

namespace MenuSerivce.API.Models;

public partial class Option
{
    public long Id { get; set; }

    public long OptionGroupId { get; set; }

    public string Name { get; set; } = null!;

    public decimal ExtraPrice { get; set; }

    /// <summary>
    /// Available | OutOfStock | Inactive
    /// </summary>
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual OptionGroup OptionGroup { get; set; } = null!;
}
