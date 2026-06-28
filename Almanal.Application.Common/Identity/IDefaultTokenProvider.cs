using System.Security.Claims;

namespace Almanal.Application.Common.Identity;

public interface IDefaultTokenProvider
{
    string GenerateToken(string subject, bool encryptSub = true);

    string GenerateToken(ICollection<Claim> claims);

    string GenerateToken(string email, string displayName, ICollection<Claim> moreClaims = null);

    bool ValidateToken(string token);
}