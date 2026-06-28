namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;

public class ChangePasswordRequest
{
    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    public string CurrentPassword { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    public string NewPassword { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    public string ConfirmPassword { get; set; }
}