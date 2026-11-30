using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PasswordSecurity
{
    /// <summary>
    /// Provides functions for hashing passwords and verifying them.
    /// </summary>
    public class PasswordHasher
    {
        /// <summary>
        /// Generates a SHA-256 hash of the entered password and returns the hash as a string.
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentNullException("password");
            }

            // uses SHA256 to compute the passwords hash, and converts it to Base64 for a return value
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Checks whether a password matches its previously generated hash.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash)){
                return false;
            }

            return HashPassword(password) == storedHash;
        }
    }
}
