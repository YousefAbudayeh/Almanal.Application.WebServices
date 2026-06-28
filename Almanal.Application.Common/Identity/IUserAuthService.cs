namespace Almanal.Application.Common.Identity;

using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;

public interface  IUserAuthService
{
    Task<Response<RegistrationResponse>> Register(RegistrationRequest request);

    Task<Response<LoginResponse>> Login(LoginRequest request);
}