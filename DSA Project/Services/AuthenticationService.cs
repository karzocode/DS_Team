using System;
using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.Services
{
    /// <summary>
    /// Centralized authentication service for the Cinema Ticket Booking System.
    ///
    /// Why Dictionary?
    /// Dictionary&lt;string, Customer&gt; maps a normalised username directly to its
    /// Customer object in O(1) average time.  TryGetValue lets us locate an
    /// account without iterating the entire collection, which would be O(n).
    ///
    /// Single source of truth: AuthenticationService.CurrentCustomer is the only
    /// place that holds the authenticated user identity.  Every screen that needs
    /// to know who is logged in reads this property directly.
    /// </summary>
    public static class AuthenticationService
    {
        // --- HARDCODED CREDENTIALS NOTICE ---
        // Credentials are stored here as plain text because this is an offline
        // academic teaching project.  Plain-text passwords are NOT suitable for
        // production authentication.  In a real system, passwords would be hashed
        // (e.g. using BCrypt) and stored in a secure database.
        // ------------------------------------

        /// <summary>
        /// Dictionary that maps lowercase normalised usernames to Customer objects.
        /// Using a Dictionary gives O(1) average lookup — no linear search needed.
        /// </summary>
        private static readonly Dictionary<string, Customer> accounts =
            new Dictionary<string, Customer>
            {
                // Administrator account
                {
                    "admin",
                    new Customer(
                        username:  "admin",
                        password:  "1234",
                        fullName:  "Administrator",
                        isAdmin:   true)
                },
                // Customer demonstration account
                {
                    "user",
                    new Customer(
                        username:  "user",
                        password:  "1234",
                        fullName:  "Ahmed Ali",
                        isAdmin:   false)
                }
            };

        /// <summary>
        /// The currently authenticated customer.
        /// Set to the matching Customer after a successful login.
        /// Remains null while no one is logged in.
        /// </summary>
        public static Customer CurrentCustomer { get; set; }

        /// <summary>
        /// Attempts to authenticate the supplied credentials.
        ///
        /// Algorithm:
        ///   1. Guard against null / empty inputs.
        ///   2. Normalise the username: trim whitespace and convert to lowercase.
        ///   3. Use Dictionary.TryGetValue for O(1) account lookup — not a loop.
        ///   4. Compare the supplied password with the stored password.
        ///      (Passwords are compared as-is; they are case-sensitive.)
        ///   5. On success, set CurrentCustomer and return the Customer object.
        ///   6. On failure, leave CurrentCustomer unchanged and return null.
        ///
        /// Username normalisation examples:
        ///   "user"  → "user"   ✓
        ///   "USER"  → "user"   ✓
        ///   " User" → "user"   ✓
        ///   "AdMiN" → "admin"  ✓
        /// </summary>
        /// <param name="username">The username entered by the user.</param>
        /// <param name="password">The password entered by the user.</param>
        /// <returns>The authenticated Customer, or null if authentication fails.</returns>
        public static Customer Authenticate(string username, string password)
        {
            // Guard: reject null or empty inputs immediately.
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            // Normalise the username: trim leading/trailing spaces, then lowercase.
            // Password comparison is intentionally case-sensitive (not normalised).
            string normalised = username.Trim().ToLower();

            // Dictionary.TryGetValue performs an O(1) hash-table lookup.
            // No linear search through the collection.
            Customer found;
            if (!accounts.TryGetValue(normalised, out found))
                return null;   // Unknown username.

            // Compare passwords — case-sensitive.
            if (found.Password != password)
                return null;   // Wrong password.

            // Authentication succeeded: update the single source of truth.
            CurrentCustomer = found;
            return found;
        }

        /// <summary>
        /// Clears the authenticated session (used when the user logs out).
        /// </summary>
        public static void Logout()
        {
            CurrentCustomer = null;
        }
    }
}

