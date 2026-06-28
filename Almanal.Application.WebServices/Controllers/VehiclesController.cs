using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.Vehicles;
using Almanal.Application.WebServices.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class VehiclesController : ControllerBase
{
    private readonly IVehiclesService vehiclesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public VehiclesController(IVehiclesService vehiclesService, IStringLocalizer<SharedResource> localizer)
    {
        this.vehiclesService = vehiclesService;
        this.localizer = localizer;
    }

    [HttpPost("filter")]
    [ProducesResponseType(typeof(Response<ICollection<VehicleListViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Filter([FromBody] VehicleFilterRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.vehiclesService.FilterVehicles(subject, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost("vehicles")]
    [ProducesResponseType(typeof(Response<ICollection<VehicleListViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Vehicles()
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.vehiclesService.GetVehicles(subject);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{caseId:guid}/vehicle-details")]
    [ProducesResponseType(typeof(Response<ICollection<VehicleListViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VehicleDetails(Guid caseId)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.vehiclesService.GetVehicleDetails(subject, caseId);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddVehicle([FromBody] AddVehicleRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.vehiclesService.AddVehicle(subject, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpPut("{caseId:guid}")]
    [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateVehicle(Guid caseId, [FromBody] UpdateVehicleRequest request)
    {
        var subject = this.HttpContext.ExtractSubject();

        var result = await this.vehiclesService.UpdateVehicle(subject, caseId, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}