namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class LoginRequest
{
    [Required(ErrorMessage = "Please enter the phone and password")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Please enter the password")]
    [JsonPropertyName("password")]
    public string Password { get; set; }
}