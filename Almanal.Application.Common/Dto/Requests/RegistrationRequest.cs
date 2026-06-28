namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class RegistrationRequest
{
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name field must be {2} to {1} characters long")]
    public string Name { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [Required]
    [JsonPropertyName("password")]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    [JsonPropertyName("confirmPassword")]
    public string ConfirmPassword { get; set; }
}