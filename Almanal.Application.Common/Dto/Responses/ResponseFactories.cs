using System.Net;

namespace Almanal.Application.Common.Dto.Responses;

public partial class Response
{
    public static Response Ok(string message = null)
    {
        return new Response
        {
            Message = message,
            Success = true,
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public static Response<T> Succeed<T>(T data, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new Response<T>
        {
            Data = data,
            Success = true,
            StatusCode = (int)statusCode
        };
    }

    public static Response<T> Fail<T>(T data, string? message = null, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new Response<T>
        {
            Success = false,
            Message = message,
            StatusCode = (int)statusCode
        };
    }

    public static Response<T> Fail<T>(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new Response<T>
        {
            Success = false,
            Message = message,
            StatusCode = (int)statusCode
        };
    }

    public static Response<T> Bad<T>(string message)
    {
        return new Response<T>
        {
            Success = false,
            Message = message,
            StatusCode = (int)HttpStatusCode.BadRequest
        };
    }
}