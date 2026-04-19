using System;
using System.Collections.Generic;

namespace watchdemo.Models;

public partial class Pickuppoint
{
    public int Id { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
