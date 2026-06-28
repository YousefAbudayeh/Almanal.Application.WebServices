using Almanal.Application.Common.Models.Admin;

namespace Almanal.Staff.Shared.Domain.Dto.Staffs;

public class StaffRequest
{
    public string Email { get; init; }

    public StaffRoleType Role { get; init; }

    public string Language { get; init; }
}