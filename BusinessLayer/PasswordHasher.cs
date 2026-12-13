using System;
using System.Security.Cryptography;

namespace BusinessLayer
{
    // Stored format: base64(salt):base64(hash)
    // PBKDF2-HMAC-SHA256, 100,000 iterations, 16-byte salt, 32-byte hash.
    static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(_Derive(password, salt));
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
                return false;

            string[] parts = stored.Split(':');
            if (parts.Length != 2)
                return false;

            try
            {
                byte[] expected = Convert.FromBase64String(parts[1]);
                byte[] actual = _Derive(password, Convert.FromBase64String(parts[0]));

                // Compare every byte so the time taken doesn't reveal where they differ.
                int diff = expected.Length ^ actual.Length;
                for (int i = 0; i < expected.Length && i < actual.Length; i++)
                    diff |= expected[i] ^ actual[i];
                return diff == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] _Derive(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(HashSize);
        }
    }
}
