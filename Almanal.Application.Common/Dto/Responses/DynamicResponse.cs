using System.Net;

namespace Almanal.Application.Common.Dto.Responses;

/// <summary>
/// Used in scenarios for created item where id must be returned.
/// </summary>
public class DynamicResponse : Response<dynamic>
{
    public static DynamicResponse Create(object data, string? message = null)
    {
        return new DynamicResponse
        {
            Success = true,
            Data = data,
            StatusCode = (int)HttpStatusCode.Created,
            Message = message
        };
    }

    public static DynamicResponse Succeed(object data)
    {
        return new DynamicResponse
        {
            Success = true,
            Data = data,
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public static DynamicResponse Fail(string message, HttpStatusCode statusCode)
    {
        return new DynamicResponse
        {
            Success = false,
            Message = message,
            StatusCode = (int)statusCode
        };
    }

    public static DynamicResponse Fail(HttpStatusCode statusCode)
    {
        return new DynamicResponse
        {
            Success = false,
            Message = default(string),
            StatusCode = (int)statusCode
        };
    }
}