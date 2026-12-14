using System;
using System.Collections.Generic;
using System.Text;

namespace ChargingStation.Models
{
    public class LicensePlate
    {
        public Customer Customer { get; set; }
        public string Plate { get; set; }
        public int Mileage { get; set; }
        public List<ChargeSession> ChargeSessions { get; set; }

        public LicensePlate()
        {
            ChargeSessions = new();
        }

        public override string ToString()
        {
            return $"{Plate} ({Mileage} km)";
        }

        public string ShowChargeSessions()
        {
            StringBuilder sb = new();

            foreach(ChargeSession session in ChargeSessions)
            {
                sb.AppendLine(session.ToString());
            }

            return sb.ToString();

        }
    }
}
