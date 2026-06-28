namespace Almanal.Application.Common.Dto.Responses;

using System.Text.Json.Serialization;

public class AccessTokenResponse
{
    [JsonPropertyName("type")] 
    public string Type { get; set; } = "Bearer";

    [JsonPropertyName("token")]
    public string AccessToken { get; set; }

    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; set; }
}