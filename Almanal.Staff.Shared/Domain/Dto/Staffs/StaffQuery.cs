using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Models.Admin;

namespace Almanal.Staff.Shared.Domain.Dto.Staffs;

public class StaffQuery : PagedQuery
{
    public StaffRoleType? Role { get; set; }
}