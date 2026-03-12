using System.Security.Cryptography;
using System.Text;

namespace TransactionIngest.Utils
{
    public static class SecurityHelper
    {
        public static string HashCard(string cardNumber)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(cardNumber);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}