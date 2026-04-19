using System;
using System.Collections.Generic;

namespace watchdemo.Models;

public partial class OrdersStructure
{
    public int? Id { get; set; }

    public int? OrderId { get; set; }

    public string? Article { get; set; }

    public double? Amount { get; set; }

    public virtual Product? ArticleNavigation { get; set; }

    public virtual Order? Order { get; set; }
}
