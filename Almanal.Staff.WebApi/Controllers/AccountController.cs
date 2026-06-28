using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.Accounts;
using Almanal.Staff.Shared.ViewModels;
using Almanal.Staff.WebApi;
using Almanal.Staff.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Staff.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAccountService accountService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public AccountController(
        IAccountService accountService,
        IStringLocalizer<SharedResource> localizer)
    {
        this.accountService = accountService;
        this.localizer = localizer;
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpGet("profile")]
    [ProducesResponseType(typeof(Response<StaffProfileViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Profile()
    {
        var user = this.HttpContext.ExtractUser();

        var result = await this.accountService.GetProfile(user);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}