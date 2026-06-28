namespace Almanal.Application.Identity;

public class JwtSettings
{
    public string SecretKey { get; set; }

    public string Issuer { get; set; }

    public string Audience { get; set; }

    public string EncryptionKey { get; set; }

    public int ExpiryDurationInHours { get; set; } = 1;
}