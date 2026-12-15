using System;
using System.Collections.Generic;
using System.Text;

namespace Charging_Station_2.Models
{
    public class ChargeSession
    {
        public int Consumption { get; set; }
        public DateTime Timestamp { get; set; }
        public float Price { get; set; }

        public ChargeSession(DateTime timeStamp, int consumption, float price)
        {
            Timestamp = timeStamp;
            Consumption = consumption;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Timestamp} ~ {Consumption} kW * {Price} = € {Consumption * Price:f2}";
        }
    }
}
