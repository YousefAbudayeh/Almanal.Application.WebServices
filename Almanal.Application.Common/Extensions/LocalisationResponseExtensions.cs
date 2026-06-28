using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Enums;
namespace Almanal.Application.Common.Extensions;

using static System.Net.Mime.MediaTypeNames;

public static class LocalisationResponseExtensions
{
    // https://docs.microsoft.com/en-us/aspnet/core/web-api/handle-errors?view=aspnetcore-6.0#validation-failure-error-response
    // https://www.c-sharpcorner.com/blogs/customizing-model-validation-response-resulting-as-http-400-in-net-core
    public static BadRequestObjectResult ToResult(this ActionContext context)
    {
        var response = new Response
        {
            Message = context.ModelState.Values.FirstOrDefault(a => a.ValidationState == ModelValidationState.Invalid)?.Errors.FirstOrDefault()?.ErrorMessage
        };

        return new BadRequestObjectResult(response)
        {
            ContentTypes = { Application.Json }
        };
    }

    public static ObjectResult ToObjectResult(this HttpContext httpContext, Response response, IStringLocalizer localizer)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En && !string.IsNullOrWhiteSpace(response.Message))
            {
                response.Message = localizer[response.Message];
            }
        }

        return new ObjectResult(response) { StatusCode = response.StatusCode ?? 400, ContentTypes = { Application.Json } };
    }

    public static ObjectResult ToObjectResult<T>(this HttpContext httpContext, Response<T> response, IStringLocalizer localizer)
    {
        if (!string.IsNullOrWhiteSpace(response.Message) && httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En)
            {
                response.Message = localizer[response.Message];
            }
        }

        return new ObjectResult(response) { StatusCode = response.StatusCode ?? 400, ContentTypes = { Application.Json } };
    }

    public static ObjectResult ToObjectResult<T>(this HttpContext httpContext, PagedResponse<T> response, IStringLocalizer localizer)
    {
        if (!string.IsNullOrWhiteSpace(response.Message) && httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En)
            {
                response.Message = localizer[response.Message];
            }
        }

        return new ObjectResult(response) { StatusCode = response.StatusCode ?? 400, ContentTypes = { Application.Json } };
    }

    public static ObjectResult ToOk(this HttpContext httpContext, Response responseBody, IStringLocalizer localizer)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En)
            {
                responseBody.Message = localizer[responseBody.Message];
            }
        }

        return new OkObjectResult(responseBody);
    }

    public static ObjectResult ToOk<T>(this HttpContext httpContext, Response<T> responseBody, IStringLocalizer localizer)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En)
            {
                responseBody.Message = localizer[responseBody.Message];
            }
        }

        return new OkObjectResult(responseBody);
    }

    #region  JsonResult

    public static JsonResult ToJsonResult(this HttpContext httpContext, Response response, IStringLocalizer localizer = null)
    {
        if (localizer != null && !string.IsNullOrWhiteSpace(response.Message) && httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale == Languages.Ar)
            {
                response.Message = localizer[response.Message];
            }
        }

        return new JsonResult(response) { StatusCode = response.StatusCode ?? 400 };
    }

    public static JsonResult ToJsonResult<T>(this HttpContext httpContext, Response<T> response, IStringLocalizer? localizer = null)
    {
        if (localizer != null && !string.IsNullOrWhiteSpace(response.Message) && httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale == Languages.Ar)
            {
                response.Message = localizer[response.Message];
            }
        }

        return new JsonResult(response.Success ? response.Data : response) { StatusCode = response.StatusCode ?? 400 };
    }

    public static JsonResult ToJsonResult<T>(this HttpContext httpContext, PagedResponse<T> response, IStringLocalizer? localizer = null)
    {
        if (localizer != null && !string.IsNullOrWhiteSpace(response.Message) && httpContext.Request.Headers.TryGetValue(HeaderNames.AcceptLanguage, out var language))
        {
            var locale = language.FirstOrDefault();
            if (locale != Languages.En)
            {
                response.Message = localizer[response.Message];
            }
        }

        return new JsonResult(response) { StatusCode = response.StatusCode ?? 400 };
    }

    #endregion
}