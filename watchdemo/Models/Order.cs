using System;
using System.Collections.Generic;

namespace watchdemo.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? PickuppointId { get; set; }

    public int? ClientId { get; set; }

    public double? ReceiveCode { get; set; }

    public int? StatusId { get; set; }

    public virtual User? Client { get; set; }

    public virtual Pickuppoint? Pickuppoint { get; set; }

    public virtual Status? Status { get; set; }
}
