using Almanal.Application.Common.Dto.Responses;

namespace Almanal.Application.Common.Helpers;

public class AppException : Exception
{
    public AppException(Response response)
        : base(response.Message)
    {
        this.Response = response;
    }

    public Response Response { get; set; }
}