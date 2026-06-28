namespace Almanal.Application.Common.Helpers;

using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

public static class Hasher
{
    public static string Sha256Hex(string data)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));

            var builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("X2"));
            }

            return builder.ToString();
        }
    }

    public static string Sha1Hex(byte[] data)
    {
        using (var sha1 = SHA1.Create())
        {
            byte[] bytes = sha1.ComputeHash(data);

            var builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("X2"));
            }

            return builder.ToString();
        }
    }

    public static string Sha1Hex(string data)
    {
        return Sha1Hex(Encoding.UTF8.GetBytes(data));
    }

    public static byte[] Sha256(string data)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));
        }
    }

    public static byte[] HmacSha256(string data, string key)
    {
        using (var sha256Hash = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
        {
            return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));
        }
    }

    public static string Hash256Base64(string rawData)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToBase64String(bytes);
        }
    }

    public static string ComputeSha256B64Url(string rawData)
    {
        using (var sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Base64UrlEncoder.Encode(bytes);
        }
    }

    public static bool Verify(string dbHashedAccessCode, string inputAccessCode)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] hashedBytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(inputAccessCode));
            string hashedInputAccessCode = Convert.ToBase64String(hashedBytes);

            return hashedInputAccessCode == dbHashedAccessCode;
        }
    }
}