using System;

namespace DSA_Project.Models
{
    /// <summary>
    /// Represents a customer (or administrator) account in the cinema booking system.
    /// </summary>
    public class Customer
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public bool IsAdmin { get; set; }

        public Customer(string username, string password, string fullName, bool isAdmin = false)
        {
            Username = username;
            Password = password;
            FullName = fullName;
            IsAdmin = isAdmin;
        }
    }
}

