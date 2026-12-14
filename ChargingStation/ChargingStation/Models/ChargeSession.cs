using System;
using System.Collections.Generic;
using System.Text;

namespace ChargingStation.Models
{
    public class ChargeSession
    {
        public DateTime TimeStamp { get; set; }
        public int Consumption { get; set; }
        public float Price { get; set; }

        public ChargeSession(DateTime timeStamp, int consumption, float price)
        {
            TimeStamp = timeStamp ;
            Consumption = consumption;
            Price = price;
        }

        public override string ToString()
        {
            return $"{TimeStamp.ToLongDateString()} ~ {Consumption} kW * € {Price} = € {Consumption * Price}";
        }
    }
}
