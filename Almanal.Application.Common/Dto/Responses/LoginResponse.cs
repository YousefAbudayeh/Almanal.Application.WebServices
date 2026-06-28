namespace Almanal.Application.Common.Dto.Responses;

using System.Text.Json.Serialization;

public class LoginResponse
{
    public UserResponse User { get; set; }

    public AccessTokenResponse AccessToken { get; set; }
}