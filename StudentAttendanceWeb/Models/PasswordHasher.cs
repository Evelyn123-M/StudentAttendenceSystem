using System.Security.Cryptography;
using System.Text;

namespace StudentAttendanceWeb.Models;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool Verify(string password, string storedValue)
    {
        byte[] expected;
        try
        {
            expected = Convert.FromHexString(storedValue);
        }
        catch (FormatException)
        {
            return false;
        }

        byte[] actual = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
