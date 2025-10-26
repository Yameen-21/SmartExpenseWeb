using System.Security.Cryptography;
using System.Text;

namespace SmartExpenseWeb.Services
{
    public class PasswordHasher
    {
        public string Hash(string input)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
        public bool Verify(string input, string hash) => Hash(input) == hash;
    }
}
