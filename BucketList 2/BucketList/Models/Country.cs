using System;
using System.Collections.Generic;
using System.Text;

namespace BucketList.Models
{
    public class Country
    {
        public string Name { get; set; }
        public List<Place> Places { get; set; }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
