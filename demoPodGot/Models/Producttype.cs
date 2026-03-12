using System;
using System.Collections.Generic;

namespace demoPodGot.Models;

public partial class Producttype
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public decimal? Defectedpercent { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
