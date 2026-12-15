using Center_Parcs.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Center_Parcs.Data
{
    public static class ParkData
    {
        public static List<Cottage> GetCottages()
        {
            return new List<Cottage>
        {
            new Cottage { Name = "2 personen", Capacity = 2, PricePerNight = 80, ImageFileName = "cottage-2.jpg" },
            new Cottage { Name = "4 personen", Capacity = 4, PricePerNight = 120, ImageFileName = "cottage-4.jpg" },
            new Cottage { Name = "4 personen luxe", Capacity = 4, PricePerNight = 140, ImageFileName = "cottage-4-luxe.jpg" },
            new Cottage { Name = "6 personen", Capacity = 6, PricePerNight = 180, ImageFileName = "cottage-6.jpg" },
            new Cottage { Name = "8 personen", Capacity = 8, PricePerNight = 200, ImageFileName = "cottage-8.jpg" }
        };
        }

        public static int[] GetStayLengths()
        {
            return new int[] { 1, 2, 5, 7, 8, 12, 14, 21 };
        }
    }
}
