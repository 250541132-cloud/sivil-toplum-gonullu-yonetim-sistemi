using System;
using System.Security.Cryptography;

namespace GonulluYonetim.Helpers
{
    // Parolalar düz metin olarak saklanmaz
    public static class Parola
    {
        public static string Ozetle(string parola)
        {
            var tuz = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(Hesapla(parola, tuz));
        }

        public static bool Dogrula(string parola, string kayit)
        {
            var parca = kayit.Split(':');
            var tuz = Convert.FromBase64String(parca[0]);
            return CryptographicOperations.FixedTimeEquals(Hesapla(parola, tuz), Convert.FromBase64String(parca[1]));
        }

        private static byte[] Hesapla(string parola, byte[] tuz) =>
            Rfc2898DeriveBytes.Pbkdf2(parola, tuz, 100_000, HashAlgorithmName.SHA256, 32);
    }
}
