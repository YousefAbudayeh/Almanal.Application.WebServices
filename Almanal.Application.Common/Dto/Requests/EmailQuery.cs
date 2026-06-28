namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel.DataAnnotations;

public class EmailQuery
{
    [EmailAddress]
    public string Email { get; set; }
}