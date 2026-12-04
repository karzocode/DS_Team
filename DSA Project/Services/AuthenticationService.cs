using System;
using System.Collections.Generic;

namespace DSA_Project
{
    public static class AuthenticationService
    {
        // Note: This is a teaching project; credentials are stored in-memory only inside accounts.
        private static readonly Dictionary<string, Customer> accounts =
            new Dictionary<string, Customer>(StringComparer.OrdinalIgnoreCase);

        public static Customer CurrentCustomer { get; set; }

        static AuthenticationService()
        {
            accounts["admin"] = new Customer
            {
                Username = "admin",
                Password = "1234",
                FullName = "Admin",
                IsAdmin = true
            };

            accounts["user"] = new Customer
            {
                Username = "user",
                Password = "1234",
                FullName = "Ahmed Ali",
                IsAdmin = false
            };
        }

        public static Customer Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || password == null)
                return null;

            string key = username.Trim();
            Customer account;
            if (!accounts.TryGetValue(key, out account))
                return null;

            if (account.Password != password)
                return null;

            return account;
        }
    }
}
