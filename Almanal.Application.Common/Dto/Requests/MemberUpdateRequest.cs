using System.ComponentModel.DataAnnotations;

namespace Almanal.Application.Common.Dto.Requests;

public class MemberUpdateRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? DisplayName { get; set; }

    public bool? Enabled { get; set; }

    [Required]
    public bool ResetPassword { get; set; }

    [MinLength(1, ErrorMessage = "Must provide at least one role")]
    public ICollection<Guid>? RoleIds { get; set; }
}