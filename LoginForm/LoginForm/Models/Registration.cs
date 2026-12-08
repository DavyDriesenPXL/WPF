using System;
using System.Collections.Generic;
using System.Text;

namespace LoginForm.Models
{
    internal class Registration
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public Registration(string username, string password) { Username = username; Password = password; } 
        
    }
}
