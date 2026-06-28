namespace Almanal.Application.WebServices.Extensions;

using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Identity;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

public static class HttpContextExtensions
{
    public static UserRequest ExtractUser(this HttpContext httpContext)
    {
        try
        {
            var subject = httpContext.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.NameIdentifier)?.Value;
            httpContext.Request.Headers.TryGetValue("Device-Id", out StringValues deviceId);
            httpContext.Request.Headers.TryGetValue("Device-Type", out StringValues deviceType);
            httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language);

            return new UserRequest
            {
                Email = AesCrypto.Decrypt(subject),
                DeviceUid = deviceId,
                DeviceType = deviceType,
                Language = language
            };
        }
        catch (Exception ex)
        {
            throw new AppException(Response.Fail());
        }
    }

    public static string ExtractSubject(this HttpContext httpContext)
    {
        return httpContext.User.Claims.FirstOrDefault(a => a.Type == JwtRegisteredClaimNames.Sub || a.Type == ClaimTypes.NameIdentifier)?.Value;
    }
}