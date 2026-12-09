using System;
using System.Collections.Generic;
using System.Text;

namespace LINQDemo.Models
{
    internal class JoinDemo
    {
        public static void GetOutletCity()
        {
            using (var db = new Models.Parking4Context())
            {
                var result = from
                             c in db.Cities
                             join
                             ph in db.ParkingHouses
                             on
                             c.Id equals ph.CityId
                             join
                             ps in db.ParkingSlots
                             on
                             ph.Id equals ps.ParkingHouseId
                             select new
                             {
                                 CityName = c.CityName,
                                 ParkingHouseName = ph.HouseName,
                                 ElectricSlot = ps.ElectricOutlet
                             };

                foreach(var parkingHousesSlot in result)
                {
                    Console.WriteLine(parkingHousesSlot.CityName.PadRight(8) + "\t" + parkingHousesSlot.ParkingHouseName.PadRight(8) + "\t" + parkingHousesSlot.ElectricSlot);
                }

                int totalElectricSlots = result.Where(s => s.ElectricSlot == true).Count();
                Console.WriteLine("Antal eluttag i sverige: " + totalElectricSlots);

                var slotsPerCity = from
                                   eSlots in result
                                   where
                                   eSlots.ElectricSlot == true
                                   group
                                   eSlots by eSlots.CityName;

                foreach(var group in slotsPerCity)
                {
                    Console.WriteLine(group.Key + ": " + group.Count());
                }
            }
        }
    }
}
