using System.ComponentModel.DataAnnotations;

namespace Almanal.Staff.Shared.Domain.Dto.Staffs;

public class StaffCreateRequest
{
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; }

    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name field must be {2} to {1} characters long")]
    public string DisplayName { get; set; }

    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be {2} to {1} characters long")]
    public string ConfirmPassword { get; set; }
}