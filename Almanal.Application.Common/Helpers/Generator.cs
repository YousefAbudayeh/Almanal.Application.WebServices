namespace Almanal.Application.Common.Helpers;

using IdGen;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using UUIDNext;

public static class Generator
{
    private static readonly IdGenerator IdGenerator = new IdGenerator(Math.Abs(Dns.GetHostName().GetHashCode()) & 0x3FF);

    public static long CreateId()
    {
        return IdGenerator.CreateId();
    }

    public static Guid CreateV7Guid()
    {
        return Uuid.NewDatabaseFriendly();
    }

    public static byte[] RandomBytes(int bits = 128)
    {
        var len = bits / 8;

        var data = new byte[bits / 8];

        using (var rng = new RNGCryptoServiceProvider())
        {
            for (var i = 0; i < len; i++)
            {
                rng.GetNonZeroBytes(data);
            }
        }

        return data;
    }

    public static int Otp()
    {
        return Random.Shared.Next(100000, 999999);
    }

    public static string RandomPassword(int length = 8)
    {
        const string validChars = "!@#$%&ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvwxyz";

        byte[] randomBytes = RandomBytes(length * 8);

        var builder = new StringBuilder(length);

        for (var i = 0; i < length; i++)
        {
            builder.Append(validChars[randomBytes[i] % validChars.Length]);
        }

        return builder.ToString();
    }
}