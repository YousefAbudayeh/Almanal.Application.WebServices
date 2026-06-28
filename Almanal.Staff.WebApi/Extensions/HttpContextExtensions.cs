using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Microsoft.Net.Http.Headers;
using System.Security.Claims;

namespace Almanal.Staff.WebApi.Extensions;

public static class HttpContextExtensions
{
    public static StaffRequest ExtractUser(this HttpContext httpContext)
    {
        try
        {
            var subject = httpContext.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = httpContext.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.Role)?.Value;
            httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language);

            Enum.TryParse(roleClaim, true, out StaffRoleType role);

            return new StaffRequest
            {
                Email = subject,
                Role = role,
                Language = language
            };
        }
        catch (Exception ex)
        {
            throw new AppException(Response.Fail());
        }
    }
}
