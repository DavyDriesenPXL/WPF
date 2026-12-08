using LoginForm.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LoginForm.Services
{
    internal class UserManager
    {
        Dictionary<string, string> _users = new();
        
        public bool Register(string username, string password)
        {
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                if (!_users.ContainsKey(username))
                {
                    _users.Add(username, HashPassword(password));

                    return true;
                }
            }

            return false;
        }

        public bool TryLogin(Registration credentials)
        {
            string hashedPassword = HashPassword(credentials.Password);

            if (_users.ContainsKey(credentials.Username))
            {
                return _users[credentials.Username].Equals(hashedPassword);
            }

            return false;
        }

        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
