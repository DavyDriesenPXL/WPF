using System;
using System.Collections.Generic;
using System.Text;

namespace Center_Parcs.Models
{
    public class Cottage
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string ImageFileName { get; set; }

        public decimal CalculatePrice(int nights)
        {
            return PricePerNight * nights;
        }

        public override string ToString()
        {
            return $"{Name} ({PricePerNight:C0} per nacht)";
        }
    }
}
