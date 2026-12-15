using System;
using System.Collections.Generic;
using System.Text;

namespace BucketList.Models
{
    public class Place
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public bool IsVisited { get; set; }
        public string ImageSource { get; set; }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
