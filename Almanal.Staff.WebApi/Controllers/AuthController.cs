using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Staff.Domain.Services.Users;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.Responses.Staffs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Staff.WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IStaffUsersService authService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public AuthController(IStaffUsersService authService, IStringLocalizer<SharedResource> localizer)
    {
        this.authService = authService;
        this.localizer = localizer;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(Response), StatusCodes.Status428PreconditionRequired)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] StaffCreateRequest request)
    {
        var result = await this.authService.Create(request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(UserLoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status428PreconditionRequired)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] StaffLoginRequest request)
    {
        var result = await this.authService.Login(request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}
