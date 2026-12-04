using System;
using System.Collections.Generic;

namespace MenuSerivce.API.Models;

public partial class ProductOptionGroup
{
    public long ProductId { get; set; }

    public long OptionGroupId { get; set; }

    public int DisplayOrder { get; set; }

    public virtual OptionGroup OptionGroup { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
