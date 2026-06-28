namespace Almanal.Application.Common.Dto.Responses;

using System.Text.Json.Serialization;

public class UserResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("phone")]
    public string Phone { get; set; }
}