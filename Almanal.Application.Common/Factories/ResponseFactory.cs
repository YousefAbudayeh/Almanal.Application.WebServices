
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models;

namespace Almanal.Application.Common.Factories;

public static class ResponseFactory
{
    public static Response<LoginResponse> CreateLoginResponse(CustomerAccount user, string token)
    {
        return new Response<LoginResponse>
        {
            Message = "Logged in successfully",
            Success = true,
            StatusCode = 200,
            Data = new LoginResponse
            {
                AccessToken = new AccessTokenResponse { AccessToken = token },
                User = new UserResponse
                {
                    Name = user.Establishment.EstablishmentNameEn,
                    Phone = user.PhoneNumber
                },
            }
        };
    }

    public static Response<RegistrationResponse> CreateRegisterResponse(CustomerAccountEstablishment user)
    {
        return new Response<RegistrationResponse>
        {
            Message = "Registered successfully",
            Success = true,
            StatusCode = 200,
            Data = new RegistrationResponse
            {
                Name = user.EstablishmentNameEn,
                Phone = user.PhoneNumber
            }
        };
    }
}