namespace Almanal.Application.Common.ViewModels;

public class CompanyMemberViewModel
{
    public string Email { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string DisplayName { get; set; }

    public bool Enabled { get; set; }

    public ICollection<Guid> RoleIds { get; set; }
}