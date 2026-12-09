using System;
using System.Collections.Generic;

namespace LINQDemo.Models;

public partial class Car
{
    public int Id { get; set; }

    public string? Plate { get; set; }

    public string? Make { get; set; }

    public string? Color { get; set; }

    public int? ParkingSlotId { get; set; }

    public virtual ParkingSlot? ParkingSlot { get; set; }
}
