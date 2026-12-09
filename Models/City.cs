using System;
using System.Collections.Generic;

namespace LINQDemo.Models;

public partial class City
{
    public int Id { get; set; }

    public string CityName { get; set; } = null!;

    public virtual ICollection<ParkingHouse> ParkingHouses { get; set; } = new List<ParkingHouse>();
}
