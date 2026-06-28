using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models;
using Almanal.Staff.Shared.Responses.Staffs;

namespace Almanal.Staff.Shared.Factories;

public static class ResponseFactory
{
    public static Response<UserLoginResponse> CreateLoginResponse(StaffAccount user, string token)
    {
        return new Response<UserLoginResponse>
        {
            Message = "Logged in successfully",
            Success = true,
            StatusCode = 200,
            Data = new UserLoginResponse
            {
                AccessToken = new AccessTokenResponse { AccessToken = token },
                User = new Responses.Staffs.UserResponse
                {
                    Email = user.Email,
                    Role = user.StaffRoleType,
                    DisplayName = user.StaffNameAr,
                }
            }
        };
    }

    public static Response<UserLoginResponse> CreateLoginResponse(WarehouseUser user, string token)
    {
        return new Response<UserLoginResponse>
        {
            Message = "Logged in successfully",
            Success = true,
            StatusCode = 200,
            Data = new UserLoginResponse
            {
                AccessToken = new AccessTokenResponse { AccessToken = token },
                User = new Responses.Staffs.UserResponse
                {
                    Email = user.Email,
                    Role = user.StaffRoleType,
                    DisplayName = user.StaffNameAr,
                }
            }
        };
    }
}