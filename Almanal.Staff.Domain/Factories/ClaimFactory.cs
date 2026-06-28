using Almanal.Application.Common.Models.Admin;
using System.Security.Claims;

namespace Almanal.Staff.Domain.Factories;

public class ClaimFactory
{
    public static Claim Create(StaffRoleType role)
    {
        return new Claim("role", role.ToString());
    }
}