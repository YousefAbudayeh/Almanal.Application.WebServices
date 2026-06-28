using Almanal.Application.Common.Dto.Responses;

namespace Almanal.Staff.Shared.Responses.Staffs;

public class UserLoginResponse
{
    public UserResponse User { get; set; }

    public AccessTokenResponse AccessToken { get; set; }
}