namespace Almanal.Application.Common.Dto.Responses;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class RegistrationResponse
{
    [Required]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [Required]
    [JsonPropertyName("email")]
    public string Phone { get; set; }
}