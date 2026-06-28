using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.Users;
using Almanal.Application.WebServices.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService userService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public UsersController(IUserService userService, IStringLocalizer<SharedResource> localizer)
    {
        this.userService = userService;
        this.localizer = localizer;
    }

    [HttpPost("profile")]
    [ProducesResponseType(typeof(Response<UserProfileViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Profile()
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.userService.GetProfile(subject);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("dashboard")]
    [ProducesResponseType(typeof(Response<DashboardViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Register([FromBody] RegistrationRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.userService.GetDashboard(subject);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}