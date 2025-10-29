using System.Security.Cryptography;
using System.Text;

namespace Mas.Api.Core.Implementation
{
    public static class SharedService
    {
        public static string HashString(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();
                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2")); // Hex format
                }

                return builder.ToString();
            }
        }
    }
}
