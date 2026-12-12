using System;
using System.Collections.Generic;
using System.Text;

namespace Registratie.Models
{
    public class Olod
    {
        public string Name { get; set; }
        public int Credits { get; set; }

        public override string ToString()
        {
            return $"{this.Name} ({this.Credits})";
        }
    }
}
