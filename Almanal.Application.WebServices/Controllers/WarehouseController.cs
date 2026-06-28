using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.Warehouses;
using Almanal.Application.WebServices.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class WarehouseController : ControllerBase
{
    private readonly IWarehouseService warehouseService;
    private readonly IStringLocalizer<SharedResource> localizer;
    public WarehouseController(IWarehouseService warehouseService, IStringLocalizer<SharedResource> localizer)
    {
        this.warehouseService = warehouseService;
        this.localizer = localizer;
    }

    [HttpGet("{caseId:guid}/warehouse-entry")]
    [ProducesResponseType(typeof(Response<ICollection<VehicleListViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> WarehouseEntry(Guid caseId)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.warehouseService.GetWarehouseEntry(subject, caseId);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{caseId:guid}/warehouse-exit")]
    [ProducesResponseType(typeof(Response<ICollection<VehicleListViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> WarehouseExit(Guid caseId)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.warehouseService.GetWarehouseExit(subject, caseId);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("{caseId:guid}/warehouse-entry")]
    [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddWarehouseEntry(Guid caseId, [FromBody] AddWarehouseEntryRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.warehouseService.AddWarehouseEntry(subject, caseId, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("{caseId:guid}/warehouse-exit")]
    [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddWarehouseExit(Guid caseId, [FromBody] AddWarehouseExitRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.warehouseService.AddWarehouseExit(subject, caseId, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}