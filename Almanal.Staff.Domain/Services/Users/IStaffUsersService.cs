using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.Responses.Staffs;

namespace Almanal.Staff.Domain.Services.Users;

public interface IStaffUsersService
{
    Task<Response> Create(StaffCreateRequest request);
    Task<Response<UserLoginResponse>> Login(StaffLoginRequest request);
}