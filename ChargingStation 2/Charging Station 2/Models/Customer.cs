using System;
using System.Collections.Generic;
using System.Text;

namespace Charging_Station_2.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
