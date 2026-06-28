namespace Almanal.Application.Common.Dto.Responses;

using Almanal.Application.Common.Dto.Requests;
using System.Net;

public class PagedResponse<T> : ResponseBase
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public ICollection<T> Items { get; set; }

    public int PageCount => this.TotalCount % this.PageSize == 0 ? this.TotalCount / this.PageSize : (this.TotalCount / this.PageSize) + 1;

    public static PagedResponse<T> Fail(HttpStatusCode statusCode)
    {
        return new PagedResponse<T>
        {
            StatusCode = (int)statusCode,
            Message = nameof(statusCode),
            Success = false
        };
    }

    public static PagedResponse<T> Fail(string message, HttpStatusCode statusCode)
    {
        return new PagedResponse<T>
        {
            StatusCode = (int)statusCode,
            Message = message,
            Success = false
        };
    }

    public static PagedResponse<T> Forbidden(string? message = null)
    {
        return new PagedResponse<T>
        {
            StatusCode = (int)HttpStatusCode.Forbidden,
            Message = message ?? "Access is forbidden",
            Success = false
        };
    }

    public static PagedResponse<T> Fail(PagedQuery query, string message, HttpStatusCode statusCode)
    {
        return new PagedResponse<T>
        {
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            StatusCode = (int)statusCode,
            Message = message,
            Success = false
        };
    }

    public static PagedResponse<T> Ok(ICollection<T> items, int totalCount, int pageSize, int pageNumber)
    {
        return new PagedResponse<T>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            StatusCode = (int)HttpStatusCode.OK,
            Success = true
        };
    }

    public static PagedResponse<T> Ok(ICollection<T> items)
    {
        return new PagedResponse<T>
        {
            Items = items,
            StatusCode = (int)HttpStatusCode.OK,
            Success = true
        };
    }

    public static PagedResponse<T> Empty(PagedQuery query)
    {
        return new PagedResponse<T>
        {
            Items = new List<T>(0),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = 0,
            StatusCode = (int)HttpStatusCode.OK,
            Success = true
        };
    }
}