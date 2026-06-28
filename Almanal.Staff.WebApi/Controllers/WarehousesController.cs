using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.Warehouses;
using Almanal.Staff.Shared.Domain.Dto;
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
public class WarehousesController : ControllerBase
{
    private readonly IWarehousesService warehousesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public WarehousesController(IWarehousesService warehousesService, IStringLocalizer<SharedResource> localizer)
    {
        this.warehousesService = warehousesService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<WarehouseViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWarehouses()
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.warehousesService.GetWarehouses(staffRequest);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("warehouses")]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateWarehouse([FromBody] WarehouseCreateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.warehousesService.CreateWarehouse(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}