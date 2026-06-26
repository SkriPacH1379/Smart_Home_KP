using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace SmartHome_KP.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return string.Concat(
                    sha.ComputeHash(Encoding.UTF8.GetBytes(input))
                       .Select(b => b.ToString("x2"))
                );
            }
        }
    }
}