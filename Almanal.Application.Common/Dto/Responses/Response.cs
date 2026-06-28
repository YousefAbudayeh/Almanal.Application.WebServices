namespace Almanal.Application.Common.Dto.Responses;

using System.Net;

public partial class Response : ResponseBase
{
    public static Response Fail(HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new Response
        {
            Success = false,
            Message = default(string),
            StatusCode = (int)statusCode
        };
    }

    public static Response Fail(string message, HttpStatusCode statusCode)
    {
        return new Response
        {
            Success = false,
            Message = message,
            StatusCode = (int)statusCode
        };
    }

    public static Response Succeed(string message, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new Response
        {
            Success = true,
            Message = message,
            StatusCode = (int)statusCode
        };
    }

    public static Response Created(string message = null)
    {
        return new Response
        {
            Success = true,
            Message = message,
            StatusCode = (int)HttpStatusCode.Created
        };
    }

    public static Response Succeed(HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new Response
        {
            Success = true,
            Message = "Success",
            StatusCode = (int)statusCode
        };
    }

    public static Response Updated()
    {
        return new Response
        {
            Success = true,
            Message = "Updated successfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public static Response Unauthorized(string? message = null)
    {
        return new Response
        {
            Success = true,
            Message = message ?? "Unauthorized",
            StatusCode = (int)HttpStatusCode.Unauthorized
        };
    }

    public static Response Forbidden(string? message = null)
    {
        return new Response
        {
            Success = true,
            Message = message ?? "Access is forbidden",
            StatusCode = (int)HttpStatusCode.Forbidden
        };
    }
}