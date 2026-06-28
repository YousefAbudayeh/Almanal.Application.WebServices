namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;

public class ResetPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    /// <summary>
    /// OTP code sent to user when request forgot password.
    /// </summary>
    [Required]
    [StringLength(6, MinimumLength = 4)]
    public string Code { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    public string Password { get; set; }
}