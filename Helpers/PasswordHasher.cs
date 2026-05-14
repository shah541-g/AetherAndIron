using System;
using System.Security.Cryptography;
using System.Text;

namespace AetherAndIron.Helpers
{
    
    public static class PasswordHasher
    {
        
        public static string Hash(string plainText)
        {
            
            byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);

            
            byte[] hashBytes = SHA256.HashData(inputBytes);

            
            var sb = new StringBuilder();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2"));

            return sb.ToString();
        }

        
        public static bool Verify(string plainText, string storedHash)
        {
            
            string hashedInput = Hash(plainText);
            return string.Equals(hashedInput, storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
