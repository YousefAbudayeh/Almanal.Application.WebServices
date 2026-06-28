using Almanal.Application.Common.Models.Admin;

namespace Almanal.Staff.Shared.Responses.Staffs;

public class UserResponse
{
    public string DisplayName { get; set; }

    public string Email { get; set; }

    public StaffRoleType Role { get; set; }
}