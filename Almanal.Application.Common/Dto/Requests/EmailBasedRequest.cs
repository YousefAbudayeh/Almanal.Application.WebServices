using System.ComponentModel.DataAnnotations;

namespace Almanal.Application.Common.Dto.Requests;

public class EmailBasedRequest
{
    private string email;

    [EmailAddress]
    public string Email
    {
        get => this.email?.ToLower();

        set => this.email = value;
    }
}