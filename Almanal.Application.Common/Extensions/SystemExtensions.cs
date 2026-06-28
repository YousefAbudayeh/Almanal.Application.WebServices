namespace Almanal.Application.Common.Extensions;

using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

public static class SystemExtensions
{
    public static byte[] ToByteArray(this Stream @this)
    {
        @this.Position = 0;

        using (var ms = new MemoryStream())
        {
            @this.CopyTo(ms);
            ms.Seek(0, SeekOrigin.Begin);
            return ms.ToArray();
        }
    }

    public static byte[] ToByteArray(this MemoryStream @this)
    {
        @this.Position = 0;
        return @this.ToArray();
    }

    public static string ToBase64String(this Stream @this)
    {
        return Convert.ToBase64String(@this.ToByteArray());
    }

    public static Dictionary<string, string> ToStringDictionary(this IDictionary<string, object> dic)
    {
        return dic.ToDictionary(k => k.Key, v => v.Value?.ToString());
    }

    public static bool IsValidEmail(this string email)
    {
        var trimmedEmail = email.Trim();

        if (trimmedEmail.EndsWith("."))
        {
            return false;
        }

        try
        {
            var address = new MailAddress(email);
            return address.Address == trimmedEmail;
        }
        catch
        {
            return false;
        }
    }
}