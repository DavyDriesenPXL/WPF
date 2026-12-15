using System;
using System.Collections.Generic;
using System.Text;

namespace Charging_Station_2.Models
{
    public class LicensePlate
    {
        List<ChargeSession> chargeSessions;

        public Customer Customer { get; set; }
        public int Mileage { get; set; }
        public string Plate { get; set; }
        public List<ChargeSession> ChargeSessions

        {
            get
            {
                if (chargeSessions == null)
                {
                    chargeSessions = new();
                }
                return chargeSessions;
            }

        }

        public override string ToString()
        {
            return $"{Plate} ({Mileage} km)";
        }

        public string ShowChargeSessions()
        {
            StringBuilder sb = new();

            foreach (ChargeSession session in ChargeSessions)
            {
                sb.AppendLine(session.ToString());
            }

            return sb.ToString();
        }
    }
}
