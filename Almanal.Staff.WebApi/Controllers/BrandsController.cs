using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.Brands;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.ViewModels;
using Almanal.Staff.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Staff.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandsService brandsService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public BrandsController(IBrandsService brandsService, IStringLocalizer<SharedResource> localizer)
    {
        this.brandsService = brandsService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<BrandViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await this.brandsService.GetBrands();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{makerBrandCode:Guid}")]
    [ProducesResponseType(typeof(Response<BrandViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid makerBrandCode)
    {
        var result = await this.brandsService.GetBrand(makerBrandCode);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] BrandCreateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.brandsService.CreateBrand(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPut]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] BrandUpdateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.brandsService.UpdateBrand(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}