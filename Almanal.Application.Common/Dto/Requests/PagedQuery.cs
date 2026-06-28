namespace Almanal.Application.Common.Dto.Requests;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public class PagedQuery
{
    [DefaultValue(1)]
    [Range(1, 1000)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}