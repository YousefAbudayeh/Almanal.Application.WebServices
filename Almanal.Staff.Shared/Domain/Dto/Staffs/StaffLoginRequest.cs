using System.ComponentModel.DataAnnotations;

namespace Almanal.Staff.Shared.Domain.Dto.Staffs;

public class StaffLoginRequest
{
    [Required(ErrorMessage = "Please enter the email and password")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Please enter the password")]
    public string Password { get; set; }
}