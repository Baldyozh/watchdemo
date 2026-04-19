using System;
using System.Collections.Generic;

namespace watchdemo.Models;

public partial class Product
{
    public string Article { get; set; } = null!;

    public string? Name { get; set; }

    public int? UnitId { get; set; }

    public double? Price { get; set; }

    public double? MaxDiscount { get; set; }

    public int? ProducerId { get; set; }

    public int? ProviderId { get; set; }

    public int? CategoryId { get; set; }

    public double? Discount { get; set; }

    public double? Amount { get; set; }

    public string? Description { get; set; }

    public string? Picture { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Producer? Producer { get; set; }

    public virtual Provider? Provider { get; set; }

    public virtual Unit? Unit { get; set; }
}
