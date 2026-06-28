namespace Almanal.Application.Common.Helpers;

using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

public class PasswordHasher
{
    private const int IterationCount = 1000;

    public static (string salt, string password) Generate(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);

        var bytes = KeyDerivation.Pbkdf2(
            password,
            salt,
            prf: KeyDerivationPrf.HMACSHA256,
            IterationCount,
            numBytesRequested: 256 / 8);

        return (salt: Convert.ToBase64String(salt), password: Convert.ToBase64String(bytes));
    }

    public static bool Verify(string dbSalt, string dbPassword, string checkPassword)
    {
        var saltBytes = Convert.FromBase64String(dbSalt);

        var bytes = KeyDerivation.Pbkdf2(
            checkPassword,
            saltBytes,
            prf: KeyDerivationPrf.HMACSHA256,
            IterationCount,
            numBytesRequested: 256 / 8);

        return Convert.ToBase64String(bytes) == dbPassword;
    }
}