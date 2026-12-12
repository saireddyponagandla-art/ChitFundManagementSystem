
using System;
using System.Security.Cryptography;

namespace ChitFundManagementSystem.Models
{
    public static class PasswordHelper
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            return "PBKDF2-SHA256$" +
                   Iterations + "$" +
                   Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA256")
                    return false;

                int iterations = int.Parse(parts[1]);

                if (iterations < 100000 || iterations > 1000000)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(parts[2]);

                byte[] expectedHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    expectedHash.Length != HashSize)
                    return false;

                byte[] actualHash;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    actualHash = pbkdf2.GetBytes(HashSize);
                }

                int difference = 0;

                for (int i = 0; i < HashSize; i++)
                {
                    difference |=
                        actualHash[i] ^ expectedHash[i];
                }

                return difference == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
