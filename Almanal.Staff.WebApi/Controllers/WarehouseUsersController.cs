using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.Users;
using Almanal.Staff.Domain.Services.WarehouseUsers;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Responses.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Almanal.Staff.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Staff.WebApi.Controllers;

[Authorize(Roles = nameof(StaffRoleType.Admin))]
[Route("api/[controller]")]
[ApiController]
public class WarehouseUsersController : ControllerBase
{
    private readonly IWarehouseUserService warehouseUserService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public WarehouseUsersController(IWarehouseUserService warehouseUserService, IStringLocalizer<SharedResource> localizer)
    {
        this.warehouseUserService = warehouseUserService;
        this.localizer = localizer;
    }

    [HttpPost("warehouse-users")]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateWarehouseUser([FromBody] WarehouseUserCreateRequest request)
    {
        var user = this.HttpContext.ExtractUser();

        var result = await this.warehouseUserService.CreateWarehouseUser(user, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [AllowAnonymous]
    [HttpPost("warehouse-users/login")]
    [ProducesResponseType(typeof(Response<UserLoginResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> WarehouseUserLogin(WarehouseUserLoginRequest request)
    {
        var result = await this.warehouseUserService.Login(request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}