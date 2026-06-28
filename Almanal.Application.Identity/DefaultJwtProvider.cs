using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Almanal.Application.Common.Identity;

namespace Almanal.Application.Identity;

internal class DefaultJwtProvider : IDefaultTokenProvider
{
    private readonly JwtSettings settings;

    public DefaultJwtProvider(JwtSettings settings)
    {
        this.settings = settings;
    }

    // Existing
    // eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1aWQiOjI0LCJpYXQiOjE2NDY4MjI0NTAsImV4cCI6MTY0NjkwODg1MH0.eBUrqHwCTOplNqSTpqg5m59G13V8wnumH_sRyiBRqtM
    /*
        {
            "uid": 24,
            "iat": 1646822450,
            "exp": 1646908850
        }
     */
    public string GenerateToken(string subject, bool encryptSub = true)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, encryptSub ? AesCrypto.Encrypt(subject) : subject),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
        };

        return this.GenerateToken(claims);
    }

    public string GenerateToken(string subject, string displayName, ICollection<Claim> moreClaims = null)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, subject),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(JwtRegisteredClaimNames.Name, displayName),
        };

        if (moreClaims?.Any() == true)
        {
            claims.AddRange(moreClaims);
        }

        return this.GenerateToken(claims);
    }

    public string GenerateToken(ICollection<Claim> claims)
    {
        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.settings.SecretKey));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: this.settings.Issuer,
            audience: this.settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(this.settings.ExpiryDurationInHours),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }

    public bool ValidateToken(string token)
    {
        return this.ValidateToken(token, this.settings.SecretKey);
    }

    protected bool ValidateToken(string token, string secretKey)
    {
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = this.settings.Issuer,
            ValidateAudience = true,
            ValidAudience = this.settings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = new List<SecurityKey> { new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)) },
            ValidateLifetime = true
        };

        JwtSecurityToken jwt;

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
            jwt = (JwtSecurityToken)validatedToken;

            return true;
        }
        catch (SecurityTokenValidationException ex)
        {
            // Log the reason why the token is not valid
            return false;
        }
    }
}
