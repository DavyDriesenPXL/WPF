using System;
using System.Collections.Generic;
using System.Text;

namespace Center_Parcs.Models
{
    internal class Booking
    {
        public string GuestName { get; set; }
        public int NumberOfGuests { get; set; }
        public Cottage Cottage { get; set; }
        public int Nights { get; set; }

        public decimal CalculateTotalPrice()
        {
            return NumberOfGuests * Cottage.CalculatePrice(Nights);
        }

        public override string ToString()
        {
            return $"{GuestName} - {Cottage} - {Nights} nacht(en) - € {CalculateTotalPrice()}";
        }
    }
}
