namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;

public class EmailOtpVerifyRequest
{
    // [Required]
    public Guid Uid { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 4)]
    public string Otp { get; set; }
}